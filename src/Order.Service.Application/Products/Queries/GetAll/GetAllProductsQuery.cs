using Order.Service.Application.Products.DTOs;

namespace Order.Service.Application.Products.Queries.GetAll;

public record GetAllProductsQuery : IRequest<ICollection<ProductDto>>;