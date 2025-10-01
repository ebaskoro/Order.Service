namespace Order.Service.Application.Products.Commands.Create;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotNull().WithMessage("Product name is required")
            .NotEmpty().WithMessage("Product name is required");

        RuleFor(command => command.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero");

        RuleFor(command => command.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative");
    }
}