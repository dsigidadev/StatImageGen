using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using StatImageGen.Api.Core.Domain.Utils;

namespace StatImageGen.Api.Core.Infrasrtuctures;

public class Repository<T> : IRepository<T> where T : class
{
    private AppDbContext _context;
    internal DbSet<T> Set;

    public Repository(AppDbContext context)
    {
        _context = context;
        Set = _context.Set<T>();
    }

    public IQueryable<T> GetQueryable()
    {
        return Set;
    }

    public async Task<T> GetFirstOrDefaultAsync(
        Expression<Func<T, bool>>? filter = null, 
        bool tracked = true, 
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = Set;

        if (!tracked)
        {
            query = query.AsNoTracking();
        }

        if (filter != null)
        {
            query = query.Where(filter);
        }
        
        if (!includes.Any())
            return await query.FirstOrDefaultAsync();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.FirstOrDefaultAsync(); 
    }
    
    public async Task<PagedList<T>> GetPagedAsync(
        int pageNumber, int pageSize, 
        Expression<Func<T, bool>>? predicate = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, 
        Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
        bool disableTracking = true)
    {
        IQueryable<T> query = Set;
        
        if (disableTracking)
        {
            query = query.AsNoTracking();
        }
        
        if (include is not null)
        {
            query = include(query);
        }
        
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        var result = orderBy is not null
            ? await orderBy(query).ToListAsync()
            : await query.ToListAsync();

        var count = await Set.CountAsync();

        return new PagedList<T>(result, count, pageNumber, pageSize);
    }

    public async Task<List<T>> GetAllAsync(
        Expression<Func<T, bool>>? filter = null, 
        bool tracked = true,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = Set;

        if (!tracked)
        {
            query = query.AsNoTracking();
        }

        if (filter != null)
        {
            query = query.Where(filter);
        }
        
        if (!includes.Any())
            return await query.ToListAsync();

        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.ToListAsync(); 
    }

    public async Task<T> GetAsync(Expression<Func<T, bool>>? filter = null, bool tracked = true)
    {
        IQueryable<T> query = Set;

        if (!tracked)
        {
            query = query.AsNoTracking();
        }

        if (filter != null)
        {
            query = query.Where(filter);
        }
        return await query.FirstOrDefaultAsync();
    }

    public void InsertMany(IEnumerable<T> values)
        => Set.AddRange(values);
    
    public async Task InsertAsync(T entity)
        => await Set.AddAsync(entity);

    public void Update(T entity)
        => Set.Update(entity);

    public void Remove(T entity)
        => Set.Remove(entity);
}