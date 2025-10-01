using Order.Service.Application.Products.DTOs;
using Order.Service.Domain.Interfaces;
using Order.Service.Domain.Specifications;

namespace Order.Service.Application.Reports.Queries.LowStock;

public class GetLowStockReportQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetLowStockReportQuery, ICollection<ProductDto>>
{
    private const int LowStockThreshold = 5;

    public async Task<ICollection<ProductDto>> Handle(GetLowStockReportQuery request, CancellationToken cancellationToken)
    {
        var lowStockProductSpecification = new LowStockProductSpecification(LowStockThreshold);
        var products = await unitOfWork.ProductRepository.FindAllAsync(lowStockProductSpecification, cancellationToken);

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