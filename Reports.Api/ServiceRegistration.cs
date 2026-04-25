using Reports.Api.Services;
using Reports.Api.Services.Interfaces;
namespace Reports.Api;
public static class ServiceRegistration
{
    public static void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient();
        services.AddScoped<IReportService, ReportService>();
    }
}
