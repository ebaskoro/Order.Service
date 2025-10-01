using Order.Service.Application.Orders.DTOs;

namespace Order.Service.Application.Orders.Commands.Create;

public record CreateOrderCommand : IRequest<OrderSummaryDto>
{
    public required List<CreateOrderItem> Items { get; set; }

    public record CreateOrderItem
    {
        public required int Number { get; set; }

        public required Guid ProductId { get; set; }

        public required int Quantity { get; set; }
    }
}