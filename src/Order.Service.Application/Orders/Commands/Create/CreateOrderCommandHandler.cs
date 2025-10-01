using Order.Service.Application.Orders.DTOs;
using Order.Service.Application.Products.DTOs;
using Order.Service.Domain.Interfaces;
using Order.Service.Domain.ValueObjects;

namespace Order.Service.Application.Orders.Commands.Create;

public class CreateOrderCommandHandler(TimeProvider timeProvider, IOrderService orderService)
    : IRequestHandler<CreateOrderCommand, OrderSummaryDto>
{
    public async Task<OrderSummaryDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Domain.Entities.Order
        {
            CreatedAt = timeProvider.GetUtcNow(),
            Items =
            [
                ..request.Items
                    .Select(item => new OrderItem
                    {
                        Number = item.Number,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    })
            ]
        };

        order = await orderService.CreateOrderAsync(order, cancellationToken);

        return new OrderSummaryDto
        {
            Id = order.Id,
            CreatedAt = order.CreatedAt,
            Items =
            [
                ..order.Items.Select(item => new OrderItemDto
                {
                    Number = item.Number,
                    Product = new ProductSummaryDto
                    {
                        Id = item.Product.Id,
                        Name = item.Product.Name,
                        Price = item.Product.Price
                    },
                    Quantity = item.Quantity
                })
            ]
        };
    }
}