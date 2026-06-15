using MessengerLogger.Models;
using Microsoft.EntityFrameworkCore;

namespace MessengerLogger.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Message> Messages => Set<Message>();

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
            e.Property(m => m.SenderRole).HasConversion<string>();
            e.HasOne(m => m.Customer)
             .WithMany(c => c.Messages)
             .HasForeignKey(m => m.CustomerId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
