using Z_Shared.Entities;
namespace Orders.Api.Repositories.Interfaces;
public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> GetOrdersAsync(int take);
    Task<IReadOnlyList<Order>> GetOrderDetailsAsync(int take);
}
