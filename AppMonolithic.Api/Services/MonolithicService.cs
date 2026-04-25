using AppMonolithic.Api.Repositories.Interfaces;
using AppMonolithic.Api.Services.Interfaces;
using Z_Shared.Mappers;
using Z_Shared.ViewModels;
namespace AppMonolithic.Api.Services;
public class MonolithicService(IMonolithicRepository repository) : IMonolithicService
{
    public async Task<IReadOnlyList<UserViewModel>> GetUsersAsync(int take)
    {
        return (await repository.GetUsersAsync(take)).Select(ModelMapper.ToViewModel).ToList();
    }
    public async Task<IReadOnlyList<ProductViewModel>> GetProductsAsync(int take)
    {
        return (await repository.GetProductsAsync(take)).Select(ModelMapper.ToViewModel).ToList();
    }
    public async Task<IReadOnlyList<OrderViewModel>> GetOrdersAsync(int take)
    {
        return (await repository.GetOrdersAsync(take)).Select(ModelMapper.ToViewModel).ToList();
    }
    public async Task<IReadOnlyList<OrderDetailsViewModel>> GetOrderDetailsAsync(int take)
    {
        return (await repository.GetOrderDetailsAsync(take)).Select(ModelMapper.ToDetailsViewModel).ToList();
    }
    public async Task<IReadOnlyList<PaymentViewModel>> GetPaymentsAsync(int take)
    { 
        return (await repository.GetPaymentsAsync(take)).Select(ModelMapper.ToViewModel).ToList();
    }
    public Task<SalesReportViewModel> GetSalesReportAsync(int take)
    {
       return repository.GetSalesReportAsync(take);
    }
    public Task<DashboardViewModel> GetDashboardAsync(int take)
    {
       return repository.GetDashboardAsync(take);
    }
}
