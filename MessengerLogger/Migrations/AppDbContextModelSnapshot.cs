using MessengerLogger.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace MessengerLogger.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "8.0.0");

            modelBuilder.Entity("MessengerLogger.Models.Customer", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd()
                 .HasColumnType("INTEGER");
                b.Property<DateTime>("CreatedAt").HasColumnType("TEXT");
                b.Property<string>("FacebookPsid").IsRequired().HasColumnType("TEXT");
                b.HasKey("Id");
                b.HasIndex("FacebookPsid").IsUnique();
                b.ToTable("Customers");
            });

            modelBuilder.Entity("MessengerLogger.Models.Message", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd()
                 .HasColumnType("INTEGER");
                b.Property<string>("AttachmentUrl").HasColumnType("TEXT");
                b.Property<int>("CustomerId").HasColumnType("INTEGER");
                b.Property<string>("FacebookMid").IsRequired().HasColumnType("TEXT");
                b.Property<string>("MessageText").HasColumnType("TEXT");
                b.Property<string>("SenderRole").IsRequired().HasColumnType("TEXT");
                b.Property<DateTime>("SentAt").HasColumnType("TEXT");
                b.HasKey("Id");
                b.HasIndex("FacebookMid").IsUnique();
                b.HasIndex("CustomerId", "SentAt");
                b.ToTable("Messages");
            });

            modelBuilder.Entity("MessengerLogger.Models.Message", b =>
            {
                b.HasOne("MessengerLogger.Models.Customer", "Customer")
                 .WithMany("Messages")
                 .HasForeignKey("CustomerId")
                 .OnDelete(DeleteBehavior.Cascade)
                 .IsRequired();
                b.Navigation("Customer");
            });

            modelBuilder.Entity("MessengerLogger.Models.Customer", b =>
            {
                b.Navigation("Messages");
            });
#pragma warning restore 612, 618
        }
    }
}
