using Order.Service.Application.Products.DTOs;

namespace Order.Service.Application.Orders.DTOs;

public record OrderItemDto
{
    public required int Number { get; init; }

    public required ProductSummaryDto Product { get; init; }

    public required int Quantity { get; init; }
}