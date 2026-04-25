using Microsoft.EntityFrameworkCore;
using Orders.Api.Repositories.Interfaces;
using Z_Shared.Data;
using Z_Shared.Entities;
namespace Orders.Api.Repositories;
public class OrderRepository(ThesisDbContext dbContext) : IOrderRepository
{
    public async Task<IReadOnlyList<Order>> GetOrdersAsync(int take) => await dbContext.Orders
        .AsNoTracking()
        .Include(x => x.Items)
        .OrderBy(x => x.Id)
        .Take(take)
        .AsSplitQuery()
        .ToListAsync();

    public async Task<IReadOnlyList<Order>> GetOrderDetailsAsync(int take) => await dbContext.Orders
        .AsNoTracking()
        .Include(x => x.Items)
        .OrderByDescending(x => x.CreatedAt)
        .ThenByDescending(x => x.Id)
        .Take(take)
        .AsSplitQuery()
        .ToListAsync();
}
