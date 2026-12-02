using System.Linq.Expressions;
using System.Security.Claims;
using Apex.Portfolio.Factories;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Pagination;
using Apex.Shared.Core.Pagination.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Bonds.Issuance;

public class GetHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory)
{
    public async Task<BondModel> Handle(BondQuery query, CancellationToken cancellationToken)
    {
        Validate(query);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var entity = await db.Set<BondEntity>().AsNoTracking()
            .ByQuery(query)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Bond was not found {query.Ticker}");

        return mapperFactory.GetMapper<BondMapper>().MapToModel(entity);
    }

    private static void Validate(BondQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(query.Ticker))
            errors["Ticker"] = ["'Ticker' must not be empty."];

        if (string.IsNullOrWhiteSpace(query.UserId))
            errors["UserId"] = ["'UserId' must not be empty."];

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }
}

[Authorize]
public class GetController(GetHandler handler) : SharedController
{
    [HttpGet("Bond/Get/{ticker}")]
    [OpenApiOperation(
        operationId: "Bond.Get",
        summary: "Get Bond",
        description: "Get own Bond by ticker")]
    [OpenApiTags("Bond")]
    public async Task<BondModel> Get([FromRoute] string ticker, CancellationToken cancellationToken = default)
        => await handler.Handle(new BondQuery { Ticker = ticker, UserId = User.FindFirstValue("sub")! }, cancellationToken);
}

public class BondQuery : BaseQuery<BondEntity>
{
    public string Ticker { get; set; } = null!;
    public string UserId { get; set; } = null!;

    public override Expression<Func<BondEntity, bool>> GetExpression()
        => bond => bond.Ticker == Ticker && bond.UserId == UserId;

    public override List<Expression<Func<BondEntity, object>>> GetIncludes()
        => [bond => bond.Issuer!];
}
