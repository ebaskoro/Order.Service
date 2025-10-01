namespace Order.Service.Domain.Specifications;

public abstract class SpecificationBase<T>
    where T : class
{
    private readonly List<string> _includePaths = [];

    protected abstract Expression<Func<T, bool>> Criteria { get; }

    protected Expression<Func<T, object>>? OrderBy { get; init; }

    protected Expression<Func<T, object>>? OrderByDescending { get; init; }

    protected void Include(string includePath) => _includePaths.Add(includePath);

    public IReadOnlyCollection<string> IncludePaths => _includePaths;

    public IQueryable<T> Apply(IQueryable<T> query)
    {
        query = query.Where(Criteria);

        if (OrderBy is not null)
        {
            query = query.OrderBy(OrderBy);
        }
        else if (OrderByDescending is not null)
        {
            query = query.OrderByDescending(OrderByDescending);
        }

        return query;
    }

}