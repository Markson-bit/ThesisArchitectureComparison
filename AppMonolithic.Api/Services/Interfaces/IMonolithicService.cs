using Z_Shared.ViewModels;
namespace AppMonolithic.Api.Services.Interfaces;
public interface IMonolithicService
{
    Task<IReadOnlyList<UserViewModel>> GetUsersAsync(int take);
    Task<IReadOnlyList<ProductViewModel>> GetProductsAsync(int take);
    Task<IReadOnlyList<OrderViewModel>> GetOrdersAsync(int take);
    Task<IReadOnlyList<OrderDetailsViewModel>> GetOrderDetailsAsync(int take);
    Task<IReadOnlyList<PaymentViewModel>> GetPaymentsAsync(int take);
    Task<SalesReportViewModel> GetSalesReportAsync(int take);
    Task<DashboardViewModel> GetDashboardAsync(int take);
}
