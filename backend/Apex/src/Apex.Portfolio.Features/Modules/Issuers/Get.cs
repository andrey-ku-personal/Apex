using System.Linq.Expressions;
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
using IssuerEntity = Apex.Portfolio.Domain.Entities.Issuer.Issuer;
using ValidationException = Apex.Shared.Core.Exceptions.ValidationException;

namespace Apex.Portfolio.Features.Modules.Issuers;

public class IssuerQuery : BaseQuery<IssuerEntity>
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;

    public override Expression<Func<IssuerEntity, bool>> GetExpression()
        => issuer => issuer.Id == Id && issuer.UserId == UserId;

    public override List<Expression<Func<IssuerEntity, object>>> GetIncludes()
        => [issuer => issuer.Sector!, issuer => issuer.SubSector!, issuer => issuer.CreditRating!, issuer => issuer.TrustRating!, issuer => issuer.LegalForm!];
}

public class GetHandler(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IMapperFactory mapperFactory)
{
    public async Task<IssuerModel> Handle(IssuerQuery query, CancellationToken cancellationToken)
    {
        Validate(query);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var entity = await db.Set<IssuerEntity>().AsNoTracking()
            .ByQuery(query)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"Issuer was not found {query.Id}");

        return mapperFactory.GetMapper<IssuerMapper>().MapToModel(entity);
    }

    private static void Validate(IssuerQuery query)
    {
        var errors = new Dictionary<string, string[]>();

        if (query.Id < 1)
            errors["Id"] = ["'Id' must be greater than '0'."];

        if (string.IsNullOrWhiteSpace(query.UserId))
            errors["UserId"] = ["'UserId' must not be empty."];

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }
}

[Authorize]
public class GetController(GetHandler handler) : SharedController
{
    [HttpGet("Issuer/Get/{id:int}")]
    [OpenApiOperation(
        operationId: "Issuer.Get",
        summary: "Get Issuer",
        description: "Get own Issuer by id")]
    [OpenApiTags("Issuer")]
    public async Task<IssuerModel> Get([FromRoute] int id, CancellationToken cancellationToken = default)
        => await handler.Handle(new IssuerQuery { Id = id, UserId = UserId }, cancellationToken);
}
