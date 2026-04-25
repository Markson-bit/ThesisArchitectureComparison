using Z_Shared.Entities;
using Z_Shared.ViewModels;

namespace Z_Shared.Mappers;

public static class ModelMapper
{
    public static UserViewModel ToViewModel(AppUser user) =>
        new(user.Id, $"{user.FirstName} {user.LastName}", user.Email);

    public static ProductViewModel ToViewModel(Product product) =>
        new(product.Id, product.Name, product.Category?.Name ?? string.Empty, product.Price, product.StockQuantity);

    public static OrderViewModel ToViewModel(Order order) =>
        new(order.Id, order.UserId, order.CreatedAt, order.Status, order.Items.Count, order.Items.Sum(i => i.Quantity * i.UnitPrice));

    public static PaymentViewModel ToViewModel(Payment payment) =>
        new(payment.Id, payment.OrderId, payment.Amount, payment.PaymentMethod?.Name ?? string.Empty, payment.Status, payment.PaidAt);

    public static OrderDetailsViewModel ToDetailsViewModel(Order order) =>
        new(
            order.Id,
            order.User is null ? new UserViewModel(order.UserId, string.Empty, string.Empty) : ToViewModel(order.User!),
            order.Items.Select(i => new OrderItemViewModel(
                i.ProductId,
                i.Product?.Name ?? $"Product {i.ProductId}",
                i.Quantity,
                i.UnitPrice,
                i.Quantity * i.UnitPrice)).ToList(),
            order.Payment is null ? null : ToViewModel(order.Payment),
            order.Shipment?.Carrier,
            order.Items.Sum(i => i.Quantity * i.UnitPrice));
}
