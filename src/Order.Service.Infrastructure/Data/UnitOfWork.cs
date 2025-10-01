using Order.Service.Domain.Entities;
using Order.Service.Domain.Interfaces;
using Order.Service.Infrastructure.Data.Contexts;

namespace Order.Service.Infrastructure.Data;

public class UnitOfWork(
    IRepository<Product, Guid> productRepository,
    IRepository<Domain.Entities.Order, Guid> orderRepository,
    OrderDbContext orderDbContext)
    : IUnitOfWork
{
    public IRepository<Product, Guid> ProductRepository { get; } = productRepository;

    public IRepository<Domain.Entities.Order, Guid> OrderRepository { get; } = orderRepository;

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return orderDbContext.SaveChangesAsync(cancellationToken);
    }
}