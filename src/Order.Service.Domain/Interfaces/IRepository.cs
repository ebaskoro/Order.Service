using Order.Service.Domain.Entities;
using Order.Service.Domain.Specifications;

namespace Order.Service.Domain.Interfaces;

public interface IRepository<TEntity, in TId>
    where TEntity : EntityBase<TId>
{
    Task AddAsync(TEntity entity, CancellationToken cancellationToken);

    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken);

    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken);

    Task<ICollection<TEntity>> FindAllAsync(CancellationToken cancellationToken);

    Task<ICollection<TEntity>> FindAllAsync(SpecificationBase<TEntity> specification, CancellationToken cancellationToken);

    Task<TEntity?> FindFirstIfAnyAsync(TId id, CancellationToken cancellationToken);

    Task<TEntity?> FindFirstIfAnyAsync(SpecificationBase<TEntity> specification, CancellationToken cancellationToken);
}