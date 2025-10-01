using Order.Service.Application.Common.Exceptions;
using Order.Service.Application.Products.DTOs;
using Order.Service.Domain.Interfaces;

namespace Order.Service.Application.Products.Commands.Update;

public class UpdateProductCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.ProductRepository.FindFirstIfAnyAsync(request.Id ?? Guid.Empty, cancellationToken) ??
                      throw new NotFoundException($"Product {request.Id} does not exist");

        product.Name = request.Name;
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;

        await unitOfWork.ProductRepository.UpdateAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            StockQuantity = product.StockQuantity
        };
    }
}