using Order.Service.Application.Common.Exceptions;
using Order.Service.Application.Products.DTOs;
using Order.Service.Domain.Interfaces;

namespace Order.Service.Application.Products.Queries.GetById;

public class GetProductByIdQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.ProductRepository.FindFirstIfAnyAsync(request.Id, cancellationToken) ??
                      throw new NotFoundException($"Product {request.Id} does not exist");

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        };
    }
}