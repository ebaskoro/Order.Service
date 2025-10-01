namespace Order.Service.Application.Orders.DTOs;

public record OrderSummaryDto
{
    public required Guid Id { get; init; }

    public required List<OrderItemDto> Items { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }

    public decimal TotalAmount => Items.Sum(i => i.Product.Price * i.Quantity);
}