using Apex.Portfolio.Features.Shared;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Pagination;
using Apex.Shared.Core.Pagination.Expressions;
using Apex.Shared.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace Apex.Portfolio.Features.Modules;

public abstract class UpdateHandler<TModel, TRequest, TEntity, TQuery>(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IValidationRunner validation)
    where TRequest : TModel
    where TEntity : class
    where TQuery : BaseQuery<TEntity>
{
    protected IValidationRunner Validation => validation;

    protected IDbContextFactory<EntitiesDbContext> DbFactory { get; } = dbFactory;

    public async Task<TModel> Handle(TQuery query, TRequest request, CancellationToken cancellationToken)
    {
        await Validate(query, request, cancellationToken);

        await using var db = await DbFactory.CreateDbContextAsync(cancellationToken);
        await db.BeginTransactionAsync(cancellationToken);

        var entity = await db.Set<TEntity>()
            .ByQuery(query)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"{typeof(TEntity).Name} was not found");

        MapToEntity(request, entity);

        await db.CommitOrConflictAsync(typeof(TEntity).Name, cancellationToken);

        return await GetResult(query, cancellationToken);
    }

    protected abstract void MapToEntity(TRequest request, TEntity entity);

    protected abstract TModel MapToModel(TEntity entity);

    protected virtual Task Validate(TQuery query, TRequest request, CancellationToken cancellationToken)
        => Validation.ValidateAsync(request, cancellationToken);

    protected abstract Task<TModel> GetResult(TQuery query, CancellationToken cancellationToken);
}
