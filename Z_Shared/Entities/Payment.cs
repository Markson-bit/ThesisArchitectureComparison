namespace Z_Shared.Entities;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int PaymentMethodId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime PaidAt { get; set; }
    public Order? Order { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
}
