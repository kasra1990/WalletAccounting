using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

using SharedKernel.Application.Abstractions.Query;

namespace Framework.Infrastructure;

public static class DbSetExtensions
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 50;

    public static IQueryable<TEntity> Filter<TEntity>(
        this IQueryable<TEntity> query,
        string? predicate
    )
    {
        return string.IsNullOrEmpty(predicate) ? query : query.Where(predicate);
    }

    public static async Task<PagedList<TEntity>> Page<TEntity>(
        this IQueryable<TEntity> query,
        int? pageSize,
        int? pageIndex
    )
    {
        pageSize = pageSize is > MaxPageSize
                ? MaxPageSize
                : pageSize ?? DefaultPageSize;
        pageIndex = pageIndex is > 0 ? pageIndex : 1;

        var totalRecordCount = await query.CountAsync();
        var items = await query
            .Skip((pageIndex.Value - 1) * pageSize.Value)
            .Take(pageSize.Value)
            .ToListAsync();

        return new PagedList<TEntity>(items, totalRecordCount);
    }

    public static IQueryable<TEntity> Sort<TEntity>(this IQueryable<TEntity> query, string? sort)
    {
        return string.IsNullOrEmpty(sort) ? query : query.OrderBy(sort);
    }

    public static IQueryable<TEntity> Search<TEntity>(
        this IQueryable<TEntity> set,
        string? text = default
    )
    {
        if (string.IsNullOrEmpty(text))
            return set;

        var type = typeof(TEntity);
        var props = type.GetProperties()
            .Where(prop => prop.PropertyType == typeof(string))
            .ToList();

        if (!props.Any())
            return set;

        var parameter = Expression.Parameter(type);
        var miContains = typeof(string).GetMethod("Contains", new[] { typeof(string) });
        var ceType = Expression.Constant(text, typeof(string));

        var expressions = props.Select(prop =>
        {
            var meType = Expression.Property(parameter, prop);
            return (Expression)Expression.Call(meType, miContains!, ceType);
        });

        var beBody = expressions.Aggregate(Expression.Or);

        var lambda = Expression.Lambda<Func<TEntity, bool>>(beBody, parameter);

        return set.Where(lambda);
    }
}
