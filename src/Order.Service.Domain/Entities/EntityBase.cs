namespace Order.Service.Domain.Entities;

public abstract record EntityBase<TId>(TId Id)
{
    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}