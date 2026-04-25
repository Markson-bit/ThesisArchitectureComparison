using Z_Shared.ViewModels;
namespace Reports.Api.Services.Interfaces;
public interface IReportService
{
    Task<object> GetSalesReportFromApisAsync(int take);
    Task<DashboardViewModel> GetDashboardFromApisAsync(int take);
}
