using Order.Service.Domain.Entities;

namespace Order.Service.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(product => product.Id);

        builder.HasQueryFilter(product => !product.IsDeleted);
    }
}