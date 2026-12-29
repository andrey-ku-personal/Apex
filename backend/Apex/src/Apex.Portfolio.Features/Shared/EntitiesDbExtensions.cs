using Apex.Portfolio.Persistence;
using Apex.Shared.Core.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Apex.Portfolio.Features.Shared;

public static class EntitiesDbExtensions
{
    public static async Task CommitOrConflictAsync(this EntitiesDbContext db, string entityName, CancellationToken cancellationToken)
    {
        try
        {
            await db.CommitTransactionAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConflictException($"{entityName} already exists");
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new BadRequestException($"{entityName} references non-existing data");
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new ConflictException($"{entityName} already exists");
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            throw new BadRequestException($"{entityName} references non-existing data");
        }
    }

    public static async Task CommitOrReferenceConflictAsync(
        this EntitiesDbContext db, string entityName, CancellationToken cancellationToken)
    {
        try
        {
            await db.CommitTransactionAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            throw new ConflictException($"{entityName} is still referenced");
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.ForeignKeyViolation)
        {
            throw new ConflictException($"{entityName} is still referenced");
        }
    }
}
