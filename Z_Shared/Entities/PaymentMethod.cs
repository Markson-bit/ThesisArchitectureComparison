namespace Z_Shared.Entities;

public class PaymentMethod
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
