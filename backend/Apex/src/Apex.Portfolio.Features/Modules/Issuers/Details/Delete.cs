using System.Security.Claims;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Pagination.Expressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using BondEntity = Apex.Portfolio.Domain.Entities.Bond.Bond;
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Issuers.Details;

public class DeleteHandler(IDbContextFactory<EntitiesDbContext> dbFactory)
{
    public async Task Handle(IssuerQuery query, CancellationToken cancellationToken)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        await Validate(db, query, cancellationToken);

        await db.BeginTransactionAsync(cancellationToken);

        var entity = await db.Set<IssuerEntity>()
            .ByQuery(query)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Issuer was not found {query.Id}");

        db.Set<IssuerEntity>().Remove(entity);

        await db.CommitTransactionAsync(cancellationToken);
    }

    private static async Task Validate(EntitiesDbContext db, IssuerQuery query, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id < 1)
            errors["Id"] = ["'Id' must be greater than '0'."];

        if (string.IsNullOrWhiteSpace(query.UserId))
            errors["UserId"] = ["'UserId' must not be empty."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        if (await db.Set<BondEntity>().AnyAsync(x => x.IssuerId == query.Id && x.UserId == query.UserId, cancellationToken))
            throw new ConflictException("Issuer is used by bonds");
    }
}

[Authorize]
public class DeleteController(DeleteHandler handler) : SharedController
{
    [HttpDelete("Issuer/Delete/{id:int}")]
    [OpenApiOperation(
        operationId: "Issuer.Delete",
        summary: "Delete Issuer",
        description: "Delete own Issuer by id if it is not used by bonds")]
    [OpenApiTags("Issuer")]
    public async Task Delete([FromRoute] int id, CancellationToken cancellationToken = default)
        => await handler.Handle(new IssuerQuery { Id = id, UserId = User.FindFirstValue("sub")! }, cancellationToken);
}
