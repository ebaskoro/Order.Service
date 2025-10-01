using Order.Service.Application.Products.Commands.Create;
using Order.Service.Application.Products.DTOs;
using Order.Service.Domain.Entities;
using Order.Service.Domain.Interfaces;
using Testing.Common;

namespace Order.Service.Application.Tests.Products.Commands.Create;

public class CreateProductCommandHandlerTests : TestsFor<CreateProductCommandHandler>
{
    [Fact]
    public Task Handle_ThrowsException_WhenAddingProductThrowsException()
    {
        Arrange<IRepository<Product, Guid>>()
            .AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>())
            .ThrowsAsync<Exception>();

        return Act.Should().ThrowExactlyAsync<Exception>();
    }

    [Fact]
    public async Task Handle_ThrowsException_WhenSavingChangesThrowsException()
    {
        Arrange<IRepository<Product, Guid>>();

        Arrange<IUnitOfWork>()
            .SaveChangesAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync<Exception>();

        await Awaiting(Act).Should().ThrowExactlyAsync<Exception>();

        await Assert<IRepository<Product, Guid>>()
            .Received(1)
            .AddAsync(Arg.Any<Product>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ReturnsNonNull_WhenSavingChangesThrowsNothing()
    {
        var actual = await Act();

        actual.Should().NotBeNull();
    }

    private Func<Task<ProductDto>> Act =>
        () => Target.Handle(Fixture.Create<CreateProductCommand>(), CancellationToken.None);
}