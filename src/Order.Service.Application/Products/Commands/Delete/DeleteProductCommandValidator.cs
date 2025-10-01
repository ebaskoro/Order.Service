namespace Order.Service.Application.Products.Commands.Delete;

public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotNull().NotEmpty().WithMessage("Id must be specified");
    }
}