using Order.Service.Api.ExceptionHandlers;

namespace Order.Service.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = ApiVersionReader.Combine(
                    new HeaderApiVersionReader("X-Api-Version"),
                    new UrlSegmentApiVersionReader());
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.SerializerOptions.WriteIndented = true;
        });

        services
            .AddEndpointsApiExplorer()
            .AddSwaggerGen()
            .AddHealthChecks();

        services
            .AddProblemDetails(options =>
            {
                options.CustomizeProblemDetails = context =>
                {
                    context.ProblemDetails.Extensions.Add("requestId", context.HttpContext.TraceIdentifier);
                    context.ProblemDetails.Extensions.Add("correlationId", context.HttpContext.Request.Headers["X-Correlation-ID"]);
                    context.ProblemDetails.Extensions.Add("timestamp", DateTime.UtcNow);
                };
            })
            .AddExceptionHandler<CustomExceptionHandler>();
        
        return services;
    }
}