using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;
using StatImageGen.Api.Core.Domain.Utils;

namespace StatImageGen.Api.Core;

public interface IRepository<T> where T : class
{
    IQueryable<T> GetQueryable();
    Task<PagedList<T>> GetPagedAsync(
        int pageNumber, int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
        Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
        bool disableTracking = true);
    Task<T> GetFirstOrDefaultAsync(
        Expression<Func<T, bool>>? filter = null,
        bool tracked = true,
        params Expression<Func<T, object>>[] includes);
    Task<List<T>> GetAllAsync(
        Expression<Func<T, bool>>? filter = null, 
        bool tracked = true, 
        params Expression<Func<T, object>>[] includes);
    Task<T> GetAsync(Expression<Func<T, bool>>? filter = null, bool tracked = true);
    Task InsertAsync(T entity);
    void InsertMany(IEnumerable<T> values);
    void Remove(T entity);
    void Update(T entity);
}