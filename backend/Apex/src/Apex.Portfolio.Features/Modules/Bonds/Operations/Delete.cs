using System.Security.Claims;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Controllers;
using Apex.Shared.Core.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NSwag.Annotations;
using BondOperationEntity = Apex.Portfolio.Domain.Entities.Bond.BondOperation;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Bonds.Operations;

public class DeleteHandler(IDbContextFactory<EntitiesDbContext> dbFactory)
    : DeleteHandler<BondOperationEntity, BondOperationQuery>(dbFactory)
{
    protected override Task Validate(EntitiesDbContext db, BondOperationQuery query, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id < 1)
            errors["Id"] = ["'Id' must be greater than '0'."];

        if (string.IsNullOrWhiteSpace(query.UserId))
            errors["UserId"] = ["'UserId' must not be empty."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        return Task.CompletedTask;
    }
}

[Authorize]
public class DeleteController(DeleteHandler handler) : SharedController
{
    [HttpDelete("BondOperation/Delete/{id:int}")]
    [OpenApiOperation(
        operationId: "BondOperation.Delete",
        summary: "Delete BondOperation",
        description: "Delete own operation by id to fix a mistake")]
    [OpenApiTags("BondOperation")]
    public async Task Delete([FromRoute] int id, CancellationToken cancellationToken = default)
        => await handler.Handle(new BondOperationQuery { Id = id, UserId = User.FindFirstValue("sub")! }, cancellationToken);
}
