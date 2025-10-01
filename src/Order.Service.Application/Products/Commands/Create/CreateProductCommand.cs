using Order.Service.Application.Products.DTOs;

namespace Order.Service.Application.Products.Commands.Create;

public record CreateProductCommand : IRequest<ProductDto>
{
    public required string Name { get; set; }

    public required decimal Price { get; set; }

    public required int StockQuantity { get; set; }
}