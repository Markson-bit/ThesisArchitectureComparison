using Orders.Api.Repositories;
using Orders.Api.Repositories.Interfaces;
using Orders.Api.Services;
using Orders.Api.Services.Interfaces;
namespace Orders.Api;
public static class ServiceRegistration
{
    public static void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderService, OrderService>();
    }
}
