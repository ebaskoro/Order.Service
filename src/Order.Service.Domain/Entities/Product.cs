namespace Order.Service.Domain.Entities;

public record Product()
    : EntityBase<Guid>(Guid.NewGuid())
{
    public required string Name { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public bool IsDeleted { get; set; }
}