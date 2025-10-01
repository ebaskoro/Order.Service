using Order.Service.Application.Orders.Commands.Create;
using Order.Service.Application.Orders.DTOs;

namespace Order.Service.Api.Endpoints;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder @this)
    {
        var builder = @this.NewVersionedApi("Orders");
        var api = builder.MapGroup("api/v{version:apiVersion}/orders")
            .HasApiVersion(1, 0);

        api.MapPost("/", CreateOrderAsync)
            .WithName("CreateOrder")
            .WithSummary("Create order")
            .WithDescription("Create an order")
            .WithTags("orders");

        return @this;
    }

    [ProducesResponseType<OrderSummaryDto>(StatusCodes.Status201Created, MediaTypeNames.Application.Json)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    private static async Task<Created<OrderSummaryDto>> CreateOrderAsync(CreateOrderCommand createOrderCommand, IMediator mediator, CancellationToken cancellationToken)
    {
        var orderSummary = await mediator.Send(createOrderCommand, cancellationToken);
        return TypedResults.Created(orderSummary.Id.ToString(), orderSummary);
    }
}