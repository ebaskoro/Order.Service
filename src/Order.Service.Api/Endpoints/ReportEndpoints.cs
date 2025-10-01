using Order.Service.Application.Products.DTOs;
using Order.Service.Application.Reports.DTOs;
using Order.Service.Application.Reports.Queries.DailySummary;
using Order.Service.Application.Reports.Queries.LowStock;

namespace Order.Service.Api.Endpoints;

public static class ReportEndpoints
{
    public static IEndpointRouteBuilder MapReportEndpoints(this IEndpointRouteBuilder @this)
    {
        var builder = @this.NewVersionedApi("Reports");
        var api = builder.MapGroup("api/v{version:apiVersion}/reports")
            .HasApiVersion(1, 0);

        api.MapGet("/daily-summary", GetDailySummaryAsync)
            .WithName("GetDailySummary")
            .WithSummary("Get daily summary report")
            .WithDescription("Return today's total orders and revenue")
            .WithTags("reports");

        api.MapGet("/low-stock", GetLowStockProductsAsync)
            .WithName("GetLowStock")
            .WithSummary("Get low stock products report")
            .WithDescription("Return products with low stock")
            .WithTags("reports");

        return @this;
    }

    [ProducesResponseType<DailySummaryReportDto>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    private static async Task<Ok<DailySummaryReportDto>> GetDailySummaryAsync(IMediator mediator, CancellationToken cancellationToken = default)
    {
        var report = await mediator.Send(new GetDailySummaryReportQuery(), cancellationToken);
        return TypedResults.Ok(report);
    }

    [ProducesResponseType<ICollection<ProductDto>>(StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
    private static async Task<Ok<ICollection<ProductDto>>> GetLowStockProductsAsync(IMediator mediator, CancellationToken cancellationToken = default)
    {
        var products = await mediator.Send(new GetLowStockReportQuery(), cancellationToken);
        return TypedResults.Ok(products);
    }
}