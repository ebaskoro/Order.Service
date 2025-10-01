namespace Order.Service.Application.Products.Commands.Update;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotNull().NotEmpty().WithMessage("Id must be specified");

        RuleFor(command => command.Name)
            .NotNull().NotEmpty().WithMessage("Product name is required");

        RuleFor(command => command.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero");

        RuleFor(command => command.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative");
    }
}