using Apex.Portfolio.Persistence;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;
using MetadataEntity = Apex.Portfolio.Domain.Abstractions.Metadata;
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;

namespace Apex.Portfolio.Features.Modules.Metadata;

public class DeleteHandler(IDbContextFactory<EntitiesDbContext> dbFactory)
    : DeleteHandler<MetadataEntity, MetadataQuery>(dbFactory)
{
    protected override async Task Validate(EntitiesDbContext db, MetadataQuery query, CancellationToken cancellationToken)
    {
        if (query.Id < 1)
            throw new ValidationException(new Dictionary<string, string[]> { ["Id"] = ["'Id' must be greater than '0'."] });

        if (await db.Set<BondEntity>().AnyAsync(x => x.CurrencyId == query.Id || x.IndexCurrencyId == query.Id || x.PaymentFrequencyId == query.Id, cancellationToken))
            throw new ConflictException("Metadata is used by bonds");

        if (await db.Set<IssuerEntity>().AnyAsync(x => x.SectorId == query.Id || x.SubSectorId == query.Id || x.RiskRatingId == query.Id || x.TrustLevelId == query.Id || x.LegalFormId == query.Id, cancellationToken))
            throw new ConflictException("Metadata is used by issuers");
    }
}

[Authorize]
public class DeleteController(DeleteHandler handler) : SharedController
{
    [HttpDelete("Metadata/Delete/{id:int}")]
    [OpenApiOperation(
        operationId: "Metadata.Delete",
        summary: "Delete Metadata",
        description: "Delete Metadata by id if it is not used by bonds")]
    [OpenApiTags("Metadata")]
    public async Task Delete([FromRoute] int id, CancellationToken cancellationToken = default)
        => await handler.Handle(new MetadataQuery { Id = id }, cancellationToken);
}
