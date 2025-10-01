using Order.Service.Domain.ValueObjects;

namespace Order.Service.Infrastructure.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Domain.Entities.Order>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Order> builder)
    {
        builder.HasKey(order => order.Id);

        builder.OwnsMany(order => order.Items, item =>
        {
            item.HasKey(nameof(OrderItem.OrderId), nameof(OrderItem.Number));

            item.WithOwner().HasForeignKey(orderItem => orderItem.OrderId);

            item.HasOne(orderItem => orderItem.Product)
                .WithMany()
                .HasForeignKey(orderItem => orderItem.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}