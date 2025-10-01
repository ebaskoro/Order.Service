using Order.Service.Application.Products.DTOs;

namespace Order.Service.Application.Products.Commands.Update;

public record UpdateProductCommand : IRequest<ProductDto>
{
    public Guid? Id { get; set; }

    public required string Name { get; set; }

    public required decimal Price { get; set; }

    public required int StockQuantity { get; set; }
}