using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Pagination.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;
using InstrumentMetadataEntity = Apex.Portfolio.Domain.Abstractions.InstrumentMetadata;
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;

namespace Apex.Portfolio.Features.Modules.InstrumentMetadata.Details;

public class DeleteHandler(IDbContextFactory<EntitiesDbContext> dbFactory)
{
    public async Task Handle(int id, CancellationToken cancellationToken)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        await Validate(db, id, cancellationToken);

        await db.BeginTransactionAsync(cancellationToken);

        var entity = await db.Set<InstrumentMetadataEntity>()
            .ByQuery(new InstrumentMetadataQuery { Id = id })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"InstrumentMetadata was not found {id}");

        db.Set<InstrumentMetadataEntity>().Remove(entity);

        await db.CommitTransactionAsync(cancellationToken);
    }

    private static async Task Validate(EntitiesDbContext db, int id, CancellationToken cancellationToken)
    {
        if (id < 1)
            throw new ValidationException(new Dictionary<string, string[]> { ["Id"] = ["'Id' must be greater than '0'."] });

        if (await db.Set<BondEntity>().AnyAsync(x => x.CurrencyId == id || x.PaymentFrequencyId == id, cancellationToken))
            throw new ConflictException("InstrumentMetadata is used by bonds");

        if (await db.Set<IssuerEntity>().AnyAsync(x => x.SectorId == id || x.RatingId == id, cancellationToken))
            throw new ConflictException("InstrumentMetadata is used by issuers");
    }
}

[Authorize]
public class DeleteController(DeleteHandler handler) : SharedController
{
    [HttpDelete("InstrumentMetadata/Delete/{id:int}")]
    [OpenApiOperation(
        operationId: "InstrumentMetadata.Delete",
        summary: "Delete InstrumentMetadata",
        description: "Delete InstrumentMetadata by id if it is not used by bonds")]
    [OpenApiTags("InstrumentMetadata")]
    public async Task Delete([FromRoute] int id, CancellationToken cancellationToken = default)
        => await handler.Handle(id, cancellationToken);
}
