using Orders.Api.Repositories.Interfaces;
using Orders.Api.Services.Interfaces;
using Z_Shared.Mappers;
using Z_Shared.ViewModels;
namespace Orders.Api.Services;
public class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<IReadOnlyList<OrderViewModel>> GetOrdersAsync(int take)
    {
        return (await repository.GetOrdersAsync(take)).Select(ModelMapper.ToViewModel).ToList();
    }
    public async Task<IReadOnlyList<OrderDetailsViewModel>> GetOrderDetailsAsync(int take)
    {
        return (await repository.GetOrderDetailsAsync(take)).Select(ModelMapper.ToDetailsViewModel).ToList();
    }
}
