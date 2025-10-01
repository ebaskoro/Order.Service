using Order.Service.Application.Products.DTOs;

namespace Order.Service.Application.Products.Queries.GetById;

public class GetProductByIdQueryValidator : AbstractValidator<ProductDto>
{
    public GetProductByIdQueryValidator()
    {
        RuleFor(query => query.Id)
            .NotNull().NotEmpty().WithMessage("Id must be specified");
    }
}