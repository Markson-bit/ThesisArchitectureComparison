using AppMonolithic.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Z_Shared.Data;
using Z_Shared.Entities;
using Z_Shared.ViewModels;

namespace AppMonolithic.Api.Repositories;

public class MonolithicRepository(ThesisDbContext dbContext) : IMonolithicRepository
{
    public async Task<IReadOnlyList<AppUser>> GetUsersAsync(int take)
    {
        return await dbContext.Users.AsNoTracking().Include(x => x.Addresses).OrderBy(x => x.Id).Take(take).AsSplitQuery().ToListAsync();
    }
    public async Task<IReadOnlyList<Product>> GetProductsAsync(int take)
    {
        return await dbContext.Products.AsNoTracking().Include(x => x.Category).OrderBy(x => x.Id).Take(take).ToListAsync();
    }
    public async Task<IReadOnlyList<Order>> GetOrdersAsync(int take) 
    { 
        return await dbContext.Orders.AsNoTracking().Include(x => x.Items).OrderBy(x => x.Id).Take(take).ToListAsync();
    } 
    public async Task<IReadOnlyList<Order>> GetOrderDetailsAsync(int take)
    {
        return await dbContext.Orders
        .AsNoTracking()
        .Include(x => x.User)
        .Include(x => x.Items)
            .ThenInclude(i => i.Product)
        .Include(x => x.Payment)
            .ThenInclude(p => p!.PaymentMethod)
        .Include(x => x.Shipment)
        .OrderByDescending(x => x.CreatedAt)
        .ThenByDescending(x => x.Id)
        .Take(take)
        .AsSplitQuery()
        .ToListAsync();
    }

    public async Task<IReadOnlyList<Payment>> GetPaymentsAsync(int take) => await dbContext.Payments.AsNoTracking().Include(x => x.PaymentMethod).OrderBy(x => x.Id).Take(take).ToListAsync();

    //public async Task<SalesReportViewModel> GetSalesReportAsync(int take)
    //{
    //    var ordersCount = await dbContext.Orders.AsNoTracking().CountAsync();
    //    var productsCount = await dbContext.Products.AsNoTracking().CountAsync();
    //    var usersCount = await dbContext.Users.AsNoTracking().CountAsync();
    //    var totalSales = await dbContext.Payments.AsNoTracking().Where(x => x.Status == "Paid").SumAsync(x => x.Amount);

    //    // Explicit join is used instead of grouping by navigation property.
    //    // This is more predictable for EF Core SQL translation and avoids HTTP 500 errors in the report endpoint.
    //    var topProducts = await (
    //            from item in dbContext.OrderItems.AsNoTracking()
    //            join product in dbContext.Products.AsNoTracking()
    //                on item.ProductId equals product.Id
    //            group item by new { item.ProductId, product.Name }
    //            into productGroup
    //            select new ProductSalesViewModel(
    //                productGroup.Key.ProductId,
    //                productGroup.Key.Name,
    //                productGroup.Sum(x => x.Quantity),
    //                productGroup.Sum(x => x.Quantity * x.UnitPrice)))
    //        .OrderByDescending(x => x.SalesValue)
    //        .Take(take)
    //        .ToListAsync();

    //    return new SalesReportViewModel(ordersCount, productsCount, usersCount, totalSales, topProducts);
    //}

    public async Task<SalesReportViewModel> GetSalesReportAsync(int take)
    {
        var ordersCount = await dbContext.Orders.AsNoTracking().CountAsync();
        var productsCount = await dbContext.Products.AsNoTracking().CountAsync();
        var usersCount = await dbContext.Users.AsNoTracking().CountAsync();

        var totalSales = await dbContext.Payments
            .AsNoTracking()
            .Where(x => x.Status == "Paid")
            .SumAsync(x => x.Amount);

        var topProductsData = await (
                from item in dbContext.OrderItems.AsNoTracking()
                join product in dbContext.Products.AsNoTracking()
                    on item.ProductId equals product.Id
                group item by new { item.ProductId, product.Name }
                into productGroup
                select new
                {
                    ProductId = productGroup.Key.ProductId,
                    ProductName = productGroup.Key.Name,
                    QuantitySold = productGroup.Sum(x => x.Quantity),
                    SalesValue = productGroup.Sum(x => x.Quantity * x.UnitPrice)
                })
            .OrderByDescending(x => x.SalesValue)
            .Take(take)
            .ToListAsync();

        var topProducts = topProductsData
            .Select(x => new ProductSalesViewModel(
                x.ProductId,
                x.ProductName,
                x.QuantitySold,
                x.SalesValue))
            .ToList();

        return new SalesReportViewModel(
            ordersCount,
            productsCount,
            usersCount,
            totalSales,
            topProducts);
    }

    public async Task<DashboardViewModel> GetDashboardAsync(int take)
    {
        var usersCount = await dbContext.Users.AsNoTracking().CountAsync();
        var productsCount = await dbContext.Products.AsNoTracking().CountAsync();
        var ordersCount = await dbContext.Orders.AsNoTracking().CountAsync();
        var paymentsCount = await dbContext.Payments.AsNoTracking().CountAsync();

        var totalPaidValue = await dbContext.Payments
            .AsNoTracking()
            .Where(x => x.Status == "Paid")
            .SumAsync(x => x.Amount);

        var users = await dbContext.Users
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .Take(take)
            .Select(x => new UserViewModel(x.Id, x.FirstName + " " + x.LastName, x.Email))
            .ToListAsync();

        var products = await dbContext.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .OrderByDescending(x => x.StockQuantity)
            .Take(take)
            .Select(x => new ProductViewModel(x.Id, x.Name, x.Category != null ? x.Category.Name : string.Empty, x.Price, x.StockQuantity))
            .ToListAsync();

        var recentOrders = await dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Items)
            .OrderByDescending(x => x.CreatedAt)
            .Take(take)
            .Select(x => new OrderViewModel(x.Id, x.UserId, x.CreatedAt, x.Status, x.Items.Count, x.Items.Sum(i => i.Quantity * i.UnitPrice)))
            .ToListAsync();

        var payments = await dbContext.Payments
            .AsNoTracking()
            .Include(x => x.PaymentMethod)
            .OrderByDescending(x => x.PaidAt)
            .Take(take)
            .Select(x => new PaymentViewModel(x.Id, x.OrderId, x.Amount, x.PaymentMethod != null ? x.PaymentMethod.Name : string.Empty, x.Status, x.PaidAt))
            .ToListAsync();

        return new DashboardViewModel(usersCount, productsCount, ordersCount, paymentsCount, totalPaidValue, users, products, recentOrders, payments);
    }

}
