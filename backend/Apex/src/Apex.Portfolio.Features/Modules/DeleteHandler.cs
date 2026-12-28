using Apex.Portfolio.Features.Shared;
using Apex.Portfolio.Persistence;
using Apex.Shared.Core.Exceptions;
using Apex.Shared.Core.Pagination;
using Apex.Shared.Core.Pagination.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Apex.Portfolio.Features.Modules;

public abstract class DeleteHandler<TEntity, TQuery>(IDbContextFactory<EntitiesDbContext> dbFactory)
    where TEntity : class
    where TQuery : BaseQuery<TEntity>
{
    protected IDbContextFactory<EntitiesDbContext> DbFactory { get; } = dbFactory;

    public async Task Handle(TQuery query, CancellationToken cancellationToken)
    {
        await using var db = await DbFactory.CreateDbContextAsync(cancellationToken);
        await Validate(db, query, cancellationToken);

        await db.BeginTransactionAsync(cancellationToken);

        await DeleteDependents(db, query, cancellationToken);

        var entity = await db.Set<TEntity>()
            .ByQuery(query)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException($"{typeof(TEntity).Name} was not found");

        db.Set<TEntity>().Remove(entity);

        await db.CommitOrReferenceConflictAsync(typeof(TEntity).Name, cancellationToken);
    }

    protected virtual Task DeleteDependents(EntitiesDbContext db, TQuery query, CancellationToken cancellationToken)
        => Task.CompletedTask;

    protected virtual Task Validate(EntitiesDbContext db, TQuery query, CancellationToken cancellationToken)
        => Task.CompletedTask;
}
