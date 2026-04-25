using AppMonolithic.Api.Repositories;
using AppMonolithic.Api.Repositories.Interfaces;
using AppMonolithic.Api.Services;
using AppMonolithic.Api.Services.Interfaces;
namespace AppMonolithic.Api;
public static class ServiceRegistration
{
    public static void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IMonolithicRepository, MonolithicRepository>();
        services.AddScoped<IMonolithicService, MonolithicService>();
    }
}
