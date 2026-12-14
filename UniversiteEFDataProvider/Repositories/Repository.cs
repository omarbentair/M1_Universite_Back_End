using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UniversiteDomain.DataAdapters;
using UniversiteEFDataProvider.Data;

namespace UniversiteEFDataProvider.Repositories;

public class Repository<T>(UniversiteDbContext context) : IRepository<T> where T : class
{
    protected DbSet<T> Set => context.Set<T>();
    protected virtual IQueryable<T> Query => Set;

    public async Task<T> CreateAsync(T entity) => (await Set.AddAsync(entity)).Entity;
    public Task UpdateAsync(T entity) { Set.Update(entity); return Task.CompletedTask; }
    public virtual async Task DeleteAsync(long id)
    {
        var entity = await FindAsync(id);
        if (entity is not null) await DeleteAsync(entity);
    }
    public Task DeleteAsync(T entity) { Set.Remove(entity); return Task.CompletedTask; }
    public virtual Task<T?> FindAsync(long id) => FindAsync(new object[] { id });
    public async Task<T?> FindAsync(params object[] keyValues) => await Set.FindAsync(keyValues);
    public Task<List<T>> FindByConditionAsync(Expression<Func<T, bool>> condition) => Query.Where(condition).ToListAsync();
    public Task<List<T>> FindAllAsync() => Query.ToListAsync();
    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}
