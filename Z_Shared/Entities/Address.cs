namespace Z_Shared.Entities;

public class Address
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public AppUser? User { get; set; }
}
