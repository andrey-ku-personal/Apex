using Apex.Portfolio.Features.Shared;
using Apex.Portfolio.Persistance;
using Apex.Shared.Core.Services;
using Microsoft.EntityFrameworkCore;

namespace Apex.Portfolio.Features.Modules;

public abstract class CreateHandler<TModel, TRequest, TEntity>(
    IDbContextFactory<EntitiesDbContext> dbFactory,
    IValidationRunner validation)
    where TRequest : TModel
    where TEntity : class
{
    protected IValidationRunner Validation { get; } = validation;
    protected IDbContextFactory<EntitiesDbContext> DbFactory { get; } = dbFactory;


    public virtual async Task<TModel> Handle(TRequest request, CancellationToken cancellationToken)
    {
        await Validate(request, cancellationToken);

        await using var db = await DbFactory.CreateDbContextAsync(cancellationToken);
        await db.BeginTransactionAsync(cancellationToken);

        await BeforeMap(db, request, cancellationToken);

        var entity = MapToEntity(request);
        await db.Set<TEntity>().AddAsync(entity, cancellationToken);

        await db.CommitOrConflictAsync(typeof(TEntity).Name, cancellationToken);

        return await GetResult(request, entity, cancellationToken);
    }

    protected abstract TEntity MapToEntity(TRequest request);

    protected abstract Task<TModel> GetResult(TRequest request, TEntity entity, CancellationToken cancellationToken);

    protected virtual Task Validate(TRequest request, CancellationToken cancellationToken)
        => Validation.ValidateAsync(request, cancellationToken);


    protected virtual Task BeforeMap(EntitiesDbContext db, TRequest request, CancellationToken cancellationToken) => Task.CompletedTask;
}
