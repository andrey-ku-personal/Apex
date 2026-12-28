using System.Security.Claims;
using System.Text.Json.Serialization;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Persistence;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Extensions;
using Apex.Shared.Core.Services;
using Apex.Shared.Models.Pagination;
using CsvHelper.Configuration.Attributes;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;
using BondCouponEntity = Apex.Portfolio.Domain.Entities.Bond.BondCoupon;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Bonds.Coupons;

public class ImportRequest
{
    [JsonIgnore]
    public string UserId { get; set; } = null!;

    public string Csv { get; set; } = null!;
}

public class ImportRequestValidator : AbstractValidator<ImportRequest>
{
    public ImportRequestValidator()
    {
        RuleFor(x => x.Csv).NotNull().NotEmpty();
    }
}

public sealed class CouponCsvRecord
{
    [CsvHelper.Configuration.Attributes.Index(0)]
    [Format("dd.MM.yyyy")]
    public DateOnly Date { get; set; }

    [CsvHelper.Configuration.Attributes.Index(1)]
    public decimal Amount { get; set; }
}

public class ImportHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory,
    IValidationRunner validation,
    GetListHandler getListHandler)
{
    public async Task<PageDataResponse<BondCouponListModel>> Handle(string ticker, ImportRequest request, CancellationToken cancellationToken)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        await Validate(ticker, request, db, cancellationToken);

        var records = await ParseCoupons(request);

        await UpdateCoupons(db, ticker, request.UserId, records, cancellationToken);

        var filter = mapperFactory.GetMapper<BondCouponListMapper>().MapToFilter(request, ticker);

        return await getListHandler.Handle(filter, cancellationToken);
    }

    private async Task Validate(string ticker, ImportRequest request, EntitiesDbContext db, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(ticker) || ticker.Length > 64)
            throw new ValidationException(new Dictionary<string, string[]>
            { ["Ticker"] = ["'Ticker' must not be empty and up to '64' characters."] });

        await validation.ValidateAsync(request, cancellationToken);

        var exists = await db.Set<BondEntity>().AsNoTracking()
            .AnyAsync(bond => bond.Ticker == ticker && bond.UserId == request.UserId, cancellationToken);

        if (!exists)
            throw new NotFoundException($"Bond was not found {ticker}");
    }

    private static async Task<List<CouponCsvRecord>> ParseCoupons(ImportRequest request)
    {
        var records = await request.Csv.ParseCsvAsync<CouponCsvRecord>(
            validateRow: record => record.Date == default || record.Amount <= 0
                ? "date must be set and amount must be greater than '0'."
                : null);

        var duplicate = records.GroupBy(record => record.Date).FirstOrDefault(group => group.Count() > 1);

        if (duplicate is not null)
            throw new ValidationException(new Dictionary<string, string[]>
            { ["Csv"] = [$"Duplicate coupon date {duplicate.Key:dd.MM.yyyy}."] });

        return records;
    }

    private static async Task UpdateCoupons(EntitiesDbContext db, string ticker, string userId, List<CouponCsvRecord> records, CancellationToken cancellationToken)
    {
        var previous = db.Set<BondCouponEntity>()
            .Where(coupon => coupon.BondTicker == ticker && coupon.UserId == userId);

        db.Set<BondCouponEntity>().RemoveRange(previous);

        await db.Set<BondCouponEntity>().AddRangeAsync(
            records.Select(record => CreateCoupon(ticker, userId, record)),
            cancellationToken);

        await db.CommitTransactionAsync(cancellationToken);
    }

    private static BondCouponEntity CreateCoupon(string ticker, string userId, CouponCsvRecord record) => new()
    {
        BondTicker = ticker,
        UserId = userId,
        Date = record.Date,
        Amount = record.Amount,
    };
}

[Authorize]
public class ImportController(ImportHandler handler) : SharedController
{
    [HttpPost("BondCoupon/Import/{ticker}")]
    [OpenApiOperation(
        operationId: "BondCoupon.Import",
        summary: "Import BondCoupons",
        description: "Import coupon calendar of own bond from CSV text ('Date;Coupon' header, then 'dd.MM.yyyy;amount' rows)")]
    [OpenApiTags("BondCoupon")]
    public async Task<PageDataResponse<BondCouponListModel>> Import([FromRoute] string ticker, [FromBody] ImportRequest request, CancellationToken cancellationToken = default)
    {
        request.UserId = User.FindFirstValue("sub")!;
        return await handler.Handle(ticker, request, cancellationToken);
    }
}
