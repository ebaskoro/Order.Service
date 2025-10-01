using Order.Service.Domain.Entities;
using Order.Service.Domain.Interfaces;
using Order.Service.Infrastructure.Data;
using Order.Service.Infrastructure.Data.Contexts;
using Order.Service.Infrastructure.Data.Repositories;
using Order.Service.Infrastructure.PipelineBehaviours;

namespace Order.Service.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services
            .AddSingleton(TimeProvider.System)
            .AddMemoryCache()
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>))
            .AddDbContextFactory<OrderDbContext>(options => options.UseInMemoryDatabase("OrderDB"))
            .AddScoped<IUnitOfWork, UnitOfWork>()
            .AddScoped<IRepository<Product, Guid>, Repository<Product, Guid>>()
            .AddScoped<IRepository<Domain.Entities.Order, Guid>, Repository<Domain.Entities.Order, Guid>>();

        return services;
    }
}