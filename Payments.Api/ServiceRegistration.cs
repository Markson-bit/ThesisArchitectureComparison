using Payments.Api.Repositories;
using Payments.Api.Repositories.Interfaces;
using Payments.Api.Services;
using Payments.Api.Services.Interfaces;
namespace Payments.Api;
public static class ServiceRegistration
{
    public static void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IPaymentService, PaymentService>();
    }
}
