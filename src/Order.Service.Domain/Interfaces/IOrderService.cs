namespace Order.Service.Domain.Interfaces;

public interface IOrderService
{
    Task<Entities.Order> CreateOrderAsync(Entities.Order order, CancellationToken cancellationToken);
}