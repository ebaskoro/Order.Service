namespace Order.Service.Application.Orders.Commands.Create;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(command => command.Items)
            .NotEmpty().WithMessage("Order must contain at least one item.")
            .Must(items => items.All(item => item.Quantity > 0)).WithMessage("Item quantity must be greater than zero.")
            .Must(HaveSequentialItemNumbers).WithMessage("Item numbers must be sequential starting at 1 with no gaps or duplicates.");
    }

    private static bool HaveSequentialItemNumbers(IList<CreateOrderCommand.CreateOrderItem> items)
    {
        if (items.Count == 0) return true;

        var numbers = items.Select(item => item.Number).ToArray();

        if (numbers.Any(n => n <= 0)) return false;

        if (numbers.Distinct().Count() != numbers.Length) return false;

        return numbers.Min() == 1 && numbers.Max() == numbers.Length;
    }
}