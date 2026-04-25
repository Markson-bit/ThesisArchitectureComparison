using Reports.Api.Services.Interfaces;
using Z_Shared.ViewModels;

namespace Reports.Api.Services;

public class ReportService(IHttpClientFactory httpClientFactory, IConfiguration configuration) : IReportService
{
    public async Task<object> GetSalesReportFromApisAsync(int take)
    {
        var client = httpClientFactory.CreateClient();
        var usersUrl = configuration["Services:UsersApi"] ?? "http://localhost:5001";
        var productsUrl = configuration["Services:ProductsApi"] ?? "http://localhost:5002";
        var ordersUrl = configuration["Services:OrdersApi"] ?? "http://localhost:5003";
        var paymentsUrl = configuration["Services:PaymentsApi"] ?? "http://localhost:5004";

        var usersTask = client.GetFromJsonAsync<List<UserViewModel>>($"{usersUrl}/api/users?take={take}");
        var productsTask = client.GetFromJsonAsync<List<ProductViewModel>>($"{productsUrl}/api/products?take={take}");
        var ordersTask = client.GetFromJsonAsync<List<OrderViewModel>>($"{ordersUrl}/api/orders?take={take}");
        var paymentsTask = client.GetFromJsonAsync<List<PaymentViewModel>>($"{paymentsUrl}/api/payments?take={take}");
        await Task.WhenAll(usersTask, productsTask, ordersTask, paymentsTask);

        return new
        {
            UsersCount = usersTask.Result?.Count ?? 0,
            ProductsCount = productsTask.Result?.Count ?? 0,
            OrdersCount = ordersTask.Result?.Count ?? 0,
            PaymentsCount = paymentsTask.Result?.Count ?? 0,
            TotalPaidValue = paymentsTask.Result?.Where(x => x.Status == "Paid").Sum(x => x.Amount) ?? 0m
        };
    }

    public async Task<DashboardViewModel> GetDashboardFromApisAsync(int take)
    {
        var client = httpClientFactory.CreateClient();
        var usersUrl = configuration["Services:UsersApi"] ?? "http://localhost:5001";
        var productsUrl = configuration["Services:ProductsApi"] ?? "http://localhost:5002";
        var ordersUrl = configuration["Services:OrdersApi"] ?? "http://localhost:5003";
        var paymentsUrl = configuration["Services:PaymentsApi"] ?? "http://localhost:5004";

        var usersTask = client.GetFromJsonAsync<List<UserViewModel>>($"{usersUrl}/api/users?take={take}");
        var productsTask = client.GetFromJsonAsync<List<ProductViewModel>>($"{productsUrl}/api/products?take={take}");
        var ordersTask = client.GetFromJsonAsync<List<OrderViewModel>>($"{ordersUrl}/api/orders?take={take}");
        var paymentsTask = client.GetFromJsonAsync<List<PaymentViewModel>>($"{paymentsUrl}/api/payments?take={take}");

        await Task.WhenAll(usersTask, productsTask, ordersTask, paymentsTask);

        var users = usersTask.Result ?? new List<UserViewModel>();
        var products = productsTask.Result ?? new List<ProductViewModel>();
        var recentOrders = ordersTask.Result ?? new List<OrderViewModel>();
        var payments = paymentsTask.Result ?? new List<PaymentViewModel>();

        return new DashboardViewModel(
            users.Count,
            products.Count,
            recentOrders.Count,
            payments.Count,
            payments.Where(x => x.Status == "Paid").Sum(x => x.Amount),
            users,
            products,
            recentOrders,
            payments);
    }
}
