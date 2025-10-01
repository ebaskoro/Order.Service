using Order.Service.Application.Orders.Services;
using Order.Service.Domain.Interfaces;

namespace Order.Service.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services
            .AddMediatR(config => config.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()))
            .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}