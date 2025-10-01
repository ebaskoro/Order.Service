using Order.Service.Application.Common.Exceptions;
using Order.Service.Application.Common.Notifications;
using Order.Service.Domain.Interfaces;

namespace Order.Service.Application.Orders.Services;

public class OrderService(IUnitOfWork unitOfWork, TimeProvider timeProvider, IPublisher publisher)
    : IOrderService
{
    public async Task<Domain.Entities.Order> CreateOrderAsync(Domain.Entities.Order order, CancellationToken cancellationToken)
    {
        var groups = order.Items
            .GroupBy(item => item.ProductId)
            .Select(group => new
            {
                ProductId = group.Key,
                Quantity = group.Sum(item => item.Quantity),
                Items = group.ToList()
            })
            .ToList();

        foreach (var group in groups)
        {
            var product = await unitOfWork.ProductRepository.FindFirstIfAnyAsync(group.ProductId, cancellationToken) ??
                          throw new NotFoundException($"Product {group.ProductId} does not exist");

            if (product.StockQuantity < group.Quantity)
                throw new InsufficientStockException($"Product {group.ProductId} has insufficient stock");

            product.StockQuantity -= group.Quantity;

            await unitOfWork.ProductRepository.UpdateAsync(product, cancellationToken);
        }

        order.CreatedAt = timeProvider.GetUtcNow();
        await unitOfWork.OrderRepository.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await publisher.Publish(new OrderCreatedNotification(order.CreatedAt), cancellationToken);

        return order;
    }
}