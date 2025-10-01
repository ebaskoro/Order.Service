namespace Order.Service.Domain.Specifications;

public class OrderByDateSpecification : SpecificationBase<Entities.Order>
{
    private readonly DateTimeOffset _from;
    private readonly DateTimeOffset _to;

    public OrderByDateSpecification(DateOnly date)
    {
        _from = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        _to = _from.AddDays(1);

        Include("Items.Product");
    }

    protected override Expression<Func<Entities.Order, bool>> Criteria =>
        order => order.CreatedAt >= _from && order.CreatedAt < _to;
}