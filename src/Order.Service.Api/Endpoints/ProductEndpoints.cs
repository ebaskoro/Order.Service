using Order.Service.Application.Products.Commands.Create;
using Order.Service.Application.Products.Commands.Delete;
using Order.Service.Application.Products.Commands.Update;
using Order.Service.Application.Products.DTOs;
using Order.Service.Application.Products.Queries.GetAll;
using Order.Service.Application.Products.Queries.GetById;

namespace Order.Service.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder @this)
    {
        var builder = @this.NewVersionedApi("Products");
        var api = builder.MapGroup("api/v{version:apiVersion}/products")
            .HasApiVersion(1, 0);

        api.MapGet("/", GetAllProductsAsync)
            .WithName("GetAllProducts")
            .WithSummary("Get all products")
            .WithDescription("Get all products")
            .WithTags("products");

        api.MapGet("/{id:guid}", GetProductByIdAsync)
            .WithName("GetProductById")
            .WithSummary("Get product")
            .WithDescription("Get a product by ID")
            .WithTags("products");

        api.MapPost("/", CreateProductAsync)
            .WithName("CreateProduct")
            .WithSummary("Create product")
            .WithDescription("Create a product")
            .WithTags("products");

        api.MapPut("/{id:guid}", UpdateProductAsync)
            .WithName("UpdateProduct")
            .WithSummary("Update product")
            .WithDescription("Update a product")
            .WithTags("products");

        api.MapDelete("/{id:guid}", DeleteProductAsync)
            .WithName("DeleteProduct")
            .WithSummary("Delete product")
            .WithDescription("Delete a product")
            .WithTags("products");

        return @this;
    }

    [ProducesResponseType<ICollection<ProductDto>>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    private static async Task<Ok<ICollection<ProductDto>>> GetAllProductsAsync(IMediator mediator, CancellationToken cancellationToken = default)
    {
        var products = await mediator.Send(new GetAllProductsQuery(), cancellationToken);
        return TypedResults.Ok(products);
    }

    [ProducesResponseType<ICollection<ProductDto>>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    private static async Task<IResult> GetProductByIdAsync(Guid id, IMediator mediator, CancellationToken cancellationToken = default)
    {
        var product = await mediator.Send(new GetProductByIdQuery { Id = id }, cancellationToken);
        return TypedResults.Ok(product);
    }

    [ProducesResponseType<ProductDto>(StatusCodes.Status201Created, MediaTypeNames.Application.Json)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    private static async Task<Created<ProductDto>> CreateProductAsync(CreateProductCommand createProductCommand, IMediator mediator, CancellationToken cancellationToken = default)
    {
        var product = await mediator.Send(createProductCommand, cancellationToken);
        return TypedResults.Created(product.Id.ToString(), product);
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    private static async Task<IResult> UpdateProductAsync(Guid id, UpdateProductCommand updateProductCommand, IMediator mediator, CancellationToken cancellationToken = default)
    {
        updateProductCommand.Id = id;
        var product = await mediator.Send(updateProductCommand, cancellationToken);
        return TypedResults.Ok(product);
    }

    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    private static async Task<IResult> DeleteProductAsync(Guid id, IMediator mediator, CancellationToken cancellationToken = default)
    {
        await mediator.Send(new DeleteProductCommand { Id = id }, cancellationToken);
        return TypedResults.NoContent();
    }
}