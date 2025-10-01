namespace Order.Service.Application.Products.Commands.Delete;

public record DeleteProductCommand : IRequest
{
    public required Guid Id { get; set; }
}