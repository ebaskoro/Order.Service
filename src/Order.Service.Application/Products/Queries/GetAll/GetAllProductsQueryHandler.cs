using Order.Service.Application.Products.DTOs;
using Order.Service.Domain.Entities;
using Order.Service.Domain.Interfaces;

namespace Order.Service.Application.Products.Queries.GetAll;

public class GetAllProductsQueryHandler(IRepository<Product, Guid> repository)
    : IRequestHandler<GetAllProductsQuery, ICollection<ProductDto>>
{
    public async Task<ICollection<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await repository.FindAllAsync(cancellationToken);

        return products
            .Select(product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                StockQuantity = product.StockQuantity
            })
            .ToList();
    }
}