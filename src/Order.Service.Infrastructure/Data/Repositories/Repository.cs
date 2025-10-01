using Order.Service.Domain.Entities;
using Order.Service.Domain.Interfaces;
using Order.Service.Domain.Specifications;
using Order.Service.Infrastructure.Data.Contexts;

namespace Order.Service.Infrastructure.Data.Repositories;

public class Repository<TEntity, TId>(OrderDbContext orderDbContext) : IRepository<TEntity, TId>
    where TEntity : EntityBase<TId>
{
    private readonly DbSet<TEntity> _entities = orderDbContext.Set<TEntity>();

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await _entities.AddAsync(entity, cancellationToken);
    }

    public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        _entities.Update(entity);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        _entities.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task<ICollection<TEntity>> FindAllAsync(CancellationToken cancellationToken)
    {
        return await _entities.ToListAsync(cancellationToken);
    }

    public async Task<ICollection<TEntity>> FindAllAsync(SpecificationBase<TEntity> specification, CancellationToken cancellationToken)
    {
        var query = specification.Apply(_entities);
        query = specification.IncludePaths.Aggregate(query, (current, include) => current.Include(include));
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<TEntity?> FindFirstIfAnyAsync(TId id, CancellationToken cancellationToken)
    {
        return await _entities.FirstOrDefaultAsync(e => e.Id!.Equals(id), cancellationToken);
;    }

    public Task<TEntity?> FindFirstIfAnyAsync(SpecificationBase<TEntity> specification, CancellationToken cancellationToken)
    {
        var query = specification.Apply(_entities);
        query = specification.IncludePaths.Aggregate(query, (current, include) => current.Include(include));
        return query.FirstOrDefaultAsync(cancellationToken);
    }
}