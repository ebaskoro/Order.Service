using Order.Service.Application.Products.DTOs;

namespace Order.Service.Application.Products.Queries.GetById;

public record GetProductByIdQuery : IRequest<ProductDto>
{
    public required Guid Id { get; set; }
}