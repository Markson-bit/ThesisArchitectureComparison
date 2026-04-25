using Products.Api.Repositories;
using Products.Api.Repositories.Interfaces;
using Products.Api.Services;
using Products.Api.Services.Interfaces;
namespace Products.Api;
public static class ServiceRegistration
{
    public static void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductService, ProductService>();
    }
}
