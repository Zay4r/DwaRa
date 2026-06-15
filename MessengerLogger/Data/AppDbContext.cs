using MessengerLogger.Models;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasIndex(c => c.FacebookPsid).IsUnique();
            e.Property(c => c.FacebookPsid).IsRequired();
        });

        modelBuilder.Entity<Message>(e =>
        {
            e.HasKey(m => m.Id);
            e.HasIndex(m => m.FacebookMid).IsUnique();
            e.HasIndex(m => new { m.CustomerId, m.SentAt });
            e.HasIndex(m => new { m.CustomerId, m.IsPaymentImage, m.PaymentMarkedAt });
            e.Property(m => m.SenderRole).HasConversion<string>();
            e.HasOne(m => m.Customer)
             .WithMany(c => c.Messages)
             .HasForeignKey(m => m.CustomerId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(e =>
        {
            e.HasKey(o => o.Id);
            e.HasIndex(o => new { o.CustomerId, o.ConfirmedAt });
            e.Property(o => o.ConfirmationType).HasConversion<string>();
            e.Property(o => o.RawCustomerInfo).IsRequired();
            e.HasOne(o => o.Customer)
             .WithMany(c => c.Orders)
             .HasForeignKey(o => o.CustomerId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(o => o.SourceMessage)
             .WithMany()
             .HasForeignKey(o => o.SourceMessageId)
             .OnDelete(DeleteBehavior.SetNull);
            e.HasOne(o => o.ConfirmationMessage)
             .WithMany()
             .HasForeignKey(o => o.ConfirmationMessageId)
             .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
