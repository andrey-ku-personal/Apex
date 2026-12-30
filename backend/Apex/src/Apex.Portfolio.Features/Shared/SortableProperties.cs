using System.Collections.Concurrent;
using System.Reflection;

namespace Apex.Portfolio.Features.Shared;

public static class SortableProperties
{
    private static readonly ConcurrentDictionary<Type, string[]> Cache = new();

    public static string[] For<TEntity>() where TEntity : class
        => Cache.GetOrAdd(typeof(TEntity), type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.IsDefined(typeof(SortableAttribute), inherit: true))
            .Select(property => property.Name)
            .ToArray());

    public static bool IsValid<TEntity>(string? sortBy) where TEntity : class
        => sortBy is not null && For<TEntity>().Contains(sortBy, StringComparer.OrdinalIgnoreCase);
}
