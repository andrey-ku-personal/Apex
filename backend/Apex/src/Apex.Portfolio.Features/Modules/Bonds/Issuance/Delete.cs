using Apex.Portfolio.Persistence;
using Apex.Shared.Core.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;
using BondOperationEntity = Apex.Portfolio.Domain.Entities.Bond.BondOperation;
using BondCouponEntity = Apex.Portfolio.Domain.Entities.Bond.BondCoupon;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Bonds.Issuance;

public class DeleteHandler(IDbContextFactory<EntitiesDbContext> dbFactory)
    : DeleteHandler<BondEntity, BondQuery>(dbFactory)
{
    protected override Task Validate(EntitiesDbContext db, BondQuery query, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(query.Ticker))
            errors["Ticker"] = ["'Ticker' must not be empty."];

        if (string.IsNullOrWhiteSpace(query.UserId))
            errors["UserId"] = ["'UserId' must not be empty."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        return Task.CompletedTask;
    }

    protected override async Task DeleteDependents(EntitiesDbContext db, BondQuery query, CancellationToken cancellationToken)
    {
        await db.Set<BondOperationEntity>()
            .Where(x => x.BondTicker == query.Ticker && x.UserId == query.UserId)
            .ExecuteDeleteAsync(cancellationToken);

        await db.Set<BondCouponEntity>()
            .Where(x => x.BondTicker == query.Ticker && x.UserId == query.UserId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}

[Authorize]
public class DeleteController(DeleteHandler handler) : SharedController
{
    [HttpDelete("Bond/Delete/{ticker}")]
    public async Task Delete([FromRoute] string ticker, CancellationToken cancellationToken = default)
        => await handler.Handle(new BondQuery { Ticker = ticker, UserId = UserId }, cancellationToken);
}
