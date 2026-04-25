using Users.Api.Repositories;
using Users.Api.Repositories.Interfaces;
using Users.Api.Services;
using Users.Api.Services.Interfaces;

namespace Users.Api;

public static class ServiceRegistration
{
    public static void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
    }
}
