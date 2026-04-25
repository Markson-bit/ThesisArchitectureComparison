using Microsoft.EntityFrameworkCore;
using Z_Shared.Entities;

namespace Z_Shared.Data;

public class ThesisDbContext(DbContextOptions<ThesisDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>().ToTable("users");
        modelBuilder.Entity<Address>().ToTable("user_addresses");
        modelBuilder.Entity<Category>().ToTable("categories");
        modelBuilder.Entity<Product>().ToTable("products");
        modelBuilder.Entity<Order>().ToTable("orders");
        modelBuilder.Entity<OrderItem>().ToTable("order_items");
        modelBuilder.Entity<Payment>().ToTable("payments");
        modelBuilder.Entity<PaymentMethod>().ToTable("payment_methods");
        modelBuilder.Entity<Shipment>().ToTable("shipments");
        modelBuilder.Entity<Review>().ToTable("reviews");

        modelBuilder.Entity<AppUser>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<AppUser>().Property(x => x.FirstName).HasColumnName("first_name");
        modelBuilder.Entity<AppUser>().Property(x => x.LastName).HasColumnName("last_name");
        modelBuilder.Entity<AppUser>().Property(x => x.Email).HasColumnName("email");
        modelBuilder.Entity<AppUser>().Property(x => x.CreatedAt).HasColumnName("created_at");

        modelBuilder.Entity<Address>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<Address>().Property(x => x.UserId).HasColumnName("user_id");
        modelBuilder.Entity<Address>().Property(x => x.City).HasColumnName("city");
        modelBuilder.Entity<Address>().Property(x => x.Street).HasColumnName("street");
        modelBuilder.Entity<Address>().Property(x => x.PostalCode).HasColumnName("postal_code");

        modelBuilder.Entity<Category>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<Category>().Property(x => x.Name).HasColumnName("name");

        modelBuilder.Entity<Product>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<Product>().Property(x => x.CategoryId).HasColumnName("category_id");
        modelBuilder.Entity<Product>().Property(x => x.Name).HasColumnName("name");
        modelBuilder.Entity<Product>().Property(x => x.Price).HasColumnName("price");
        modelBuilder.Entity<Product>().Property(x => x.StockQuantity).HasColumnName("stock_quantity");

        modelBuilder.Entity<Order>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<Order>().Property(x => x.UserId).HasColumnName("user_id");
        modelBuilder.Entity<Order>().Property(x => x.CreatedAt).HasColumnName("created_at");
        modelBuilder.Entity<Order>().Property(x => x.Status).HasColumnName("status");

        modelBuilder.Entity<OrderItem>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<OrderItem>().Property(x => x.OrderId).HasColumnName("order_id");
        modelBuilder.Entity<OrderItem>().Property(x => x.ProductId).HasColumnName("product_id");
        modelBuilder.Entity<OrderItem>().Property(x => x.Quantity).HasColumnName("quantity");
        modelBuilder.Entity<OrderItem>().Property(x => x.UnitPrice).HasColumnName("unit_price");

        modelBuilder.Entity<Payment>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<Payment>().Property(x => x.OrderId).HasColumnName("order_id");
        modelBuilder.Entity<Payment>().Property(x => x.PaymentMethodId).HasColumnName("payment_method_id");
        modelBuilder.Entity<Payment>().Property(x => x.Amount).HasColumnName("amount");
        modelBuilder.Entity<Payment>().Property(x => x.Status).HasColumnName("status");
        modelBuilder.Entity<Payment>().Property(x => x.PaidAt).HasColumnName("paid_at");

        modelBuilder.Entity<PaymentMethod>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<PaymentMethod>().Property(x => x.Name).HasColumnName("name");
        modelBuilder.Entity<PaymentMethod>().Property(x => x.Provider).HasColumnName("provider");

        modelBuilder.Entity<Shipment>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<Shipment>().Property(x => x.OrderId).HasColumnName("order_id");
        modelBuilder.Entity<Shipment>().Property(x => x.Carrier).HasColumnName("carrier");
        modelBuilder.Entity<Shipment>().Property(x => x.TrackingNumber).HasColumnName("tracking_number");
        modelBuilder.Entity<Shipment>().Property(x => x.ShippedAt).HasColumnName("shipped_at");

        modelBuilder.Entity<Review>().Property(x => x.Id).HasColumnName("id");
        modelBuilder.Entity<Review>().Property(x => x.UserId).HasColumnName("user_id");
        modelBuilder.Entity<Review>().Property(x => x.ProductId).HasColumnName("product_id");
        modelBuilder.Entity<Review>().Property(x => x.Rating).HasColumnName("rating");
        modelBuilder.Entity<Review>().Property(x => x.Comment).HasColumnName("comment");
        modelBuilder.Entity<Review>().Property(x => x.CreatedAt).HasColumnName("created_at");

        modelBuilder.Entity<Product>().Property(x => x.Price).HasPrecision(12, 2);
        modelBuilder.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(12, 2);
        modelBuilder.Entity<Payment>().Property(x => x.Amount).HasPrecision(12, 2);

        modelBuilder.Entity<Payment>().HasOne(x => x.Order).WithOne(x => x.Payment).HasForeignKey<Payment>(x => x.OrderId);
        modelBuilder.Entity<Payment>().HasOne(x => x.PaymentMethod).WithMany(x => x.Payments).HasForeignKey(x => x.PaymentMethodId);
        modelBuilder.Entity<Shipment>().HasOne(x => x.Order).WithOne(x => x.Shipment).HasForeignKey<Shipment>(x => x.OrderId);
    }
}
