using Order.Service.Application.Products.Commands.Create;
using Testing.Common;

namespace Order.Service.Application.Tests.Products.Commands.Create;

public class CreateProductCommandValidatorTests : TestsFor<CreateProductCommandValidator>
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Validate_Fails_WhenNameIsNullOrEmpty(string? name)
    {
        Arrange<CreateProductCommand>(config => config
            .With(command => command.Name, name));

        var actual = Act();

        actual.ShouldHaveValidationErrorFor(command => command.Name);
        actual.Errors.Should().AllSatisfy(vf => vf.ErrorMessage.Should().Contain("name is required"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_Fails_WhenPriceIsLessThanOrEqualToZero(decimal price)
    {
        Arrange<CreateProductCommand>(config => config
            .With(command => command.Price, price));

        var actual = Act();

        actual.ShouldHaveValidationErrorFor(command => command.Price);
        actual.Errors.Should().AllSatisfy(vf => vf.ErrorMessage.Should().Be("Price must be greater than zero"));
    }

    [Fact]
    public void Validate_Fails_WhenStockQuantityIsLessThanZero()
    {
        Arrange<CreateProductCommand>(config => config
            .With(command => command.StockQuantity, -1)
            .With(command => command.Price, 100m));

        var actual = Act();

        actual.ShouldHaveValidationErrorFor(command => command.StockQuantity);
        actual.Errors.Should().AllSatisfy(vf => vf.ErrorMessage.Should().Be("Stock quantity cannot be negative"));
    }

    [Fact]
    public void Validate_Succeeds_WhenCommandIsValid()
    {
        Arrange<CreateProductCommand>(config => config
            .With(command => command.Price, 100m)
            .With(command => command.StockQuantity, 0));

        var actual = Act();

        actual.ShouldNotHaveAnyValidationErrors();
    }

    private Func<TestValidationResult<CreateProductCommand>> Act =>
        () => Target.TestValidate(Fixture.Create<CreateProductCommand>());
}