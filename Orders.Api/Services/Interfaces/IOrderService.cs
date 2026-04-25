using Z_Shared.ViewModels;
namespace Orders.Api.Services.Interfaces;
public interface IOrderService
{
    Task<IReadOnlyList<OrderViewModel>> GetOrdersAsync(int take);
    Task<IReadOnlyList<OrderDetailsViewModel>> GetOrderDetailsAsync(int take);
}
