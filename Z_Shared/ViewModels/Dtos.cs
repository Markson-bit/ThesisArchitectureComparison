namespace Z_Shared.ViewModels;

public record UserViewModel(int Id, string FullName, string Email);
public record ProductViewModel(int Id, string Name, string CategoryName, decimal Price, int StockQuantity);
public record OrderViewModel(int Id, int UserId, DateTime CreatedAt, string Status, int ItemsCount, decimal TotalValue);
public record PaymentViewModel(int Id, int OrderId, decimal Amount, string Method, string Status, DateTime PaidAt);
public record OrderDetailsViewModel(int OrderId, UserViewModel User, IReadOnlyList<OrderItemViewModel> Items, PaymentViewModel? Payment, string? ShipmentCarrier, decimal TotalValue);
public record OrderItemViewModel(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal TotalPrice);
public record SalesReportViewModel(int OrdersCount, int ProductsCount, int UsersCount, decimal TotalSales, IReadOnlyList<ProductSalesViewModel> TopProducts);
public record ProductSalesViewModel(int ProductId, string ProductName, int QuantitySold, decimal SalesValue);
public record DashboardViewModel(
    int UsersCount,
    int ProductsCount,
    int OrdersCount,
    int PaymentsCount,
    decimal TotalPaidValue,
    IReadOnlyList<UserViewModel> Users,
    IReadOnlyList<ProductViewModel> Products,
    IReadOnlyList<OrderViewModel> RecentOrders,
    IReadOnlyList<PaymentViewModel> Payments);
