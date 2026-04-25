using Z_Shared.Entities;
using Z_Shared.ViewModels;
namespace AppMonolithic.Api.Repositories.Interfaces;
public interface IMonolithicRepository
{
    Task<IReadOnlyList<AppUser>> GetUsersAsync(int take);
    Task<IReadOnlyList<Product>> GetProductsAsync(int take);
    Task<IReadOnlyList<Order>> GetOrdersAsync(int take);
    Task<IReadOnlyList<Order>> GetOrderDetailsAsync(int take);
    Task<IReadOnlyList<Payment>> GetPaymentsAsync(int take);
    Task<SalesReportViewModel> GetSalesReportAsync(int take);
    Task<DashboardViewModel> GetDashboardAsync(int take);
}
