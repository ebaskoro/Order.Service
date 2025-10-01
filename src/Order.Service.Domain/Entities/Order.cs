using Order.Service.Domain.ValueObjects;

namespace Order.Service.Domain.Entities;

public record Order()
    : EntityBase<Guid>(Guid.NewGuid())
{
    public List<OrderItem> Items { get; set; } = [];
}