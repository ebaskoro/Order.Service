using Order.Service.Domain.Entities;

namespace Order.Service.Domain.Interfaces;

public interface IUnitOfWork
{
    IRepository<Product, Guid> ProductRepository { get; }

    IRepository<Entities.Order, Guid> OrderRepository { get; }

    Task SaveChangesAsync(CancellationToken cancellationToken);
}