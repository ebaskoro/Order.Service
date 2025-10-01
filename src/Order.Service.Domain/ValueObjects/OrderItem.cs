using Order.Service.Domain.Entities;

namespace Order.Service.Domain.ValueObjects;

public record OrderItem
{
    public int Number { get; set; }

    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public int Quantity { get; set; }

    public Guid OrderId { get; set; }

    public Entities.Order Order { get; set; } = null!;
}