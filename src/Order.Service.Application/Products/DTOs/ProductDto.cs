namespace Order.Service.Application.Products.DTOs;

public record ProductDto
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public decimal Price { get; init; }

    public int StockQuantity { get; set; }
}