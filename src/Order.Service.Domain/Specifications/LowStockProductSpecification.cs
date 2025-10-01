using Order.Service.Domain.Entities;

namespace Order.Service.Domain.Specifications;

public class LowStockProductSpecification(int threshold) : SpecificationBase<Product>
{
    protected override Expression<Func<Product, bool>> Criteria =>
        product => product.StockQuantity < threshold;
}