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
                b.Property<bool>("IsPaymentImage").HasColumnType("INTEGER");
                b.Property<string>("MessageText").HasColumnType("TEXT");
                b.Property<DateTime?>("PaymentMarkedAt").HasColumnType("TEXT");
                b.Property<int?>("PaymentMarkedByMessageId").HasColumnType("INTEGER");
                b.Property<string>("ReplyToMid").HasColumnType("TEXT");
                b.Property<string>("SenderRole").IsRequired().HasColumnType("TEXT");
                b.Property<DateTime>("SentAt").HasColumnType("TEXT");
                b.HasKey("Id");
                b.HasIndex("FacebookMid").IsUnique();
                b.HasIndex("CustomerId", "SentAt");
                b.HasIndex("CustomerId", "IsPaymentImage", "PaymentMarkedAt");
                b.ToTable("Messages");
            });

            modelBuilder.Entity("MessengerLogger.Models.Order", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd()
                 .HasColumnType("INTEGER");
                b.Property<string>("AddressLine").HasColumnType("TEXT");
                b.Property<int?>("ConfirmationMessageId").HasColumnType("INTEGER");
                b.Property<string>("ConfirmationType").IsRequired().HasColumnType("TEXT");
                b.Property<DateTime>("ConfirmedAt").HasColumnType("TEXT");
                b.Property<DateTime>("CreatedAt").HasColumnType("TEXT");
                b.Property<int>("CustomerId").HasColumnType("INTEGER");
                b.Property<string>("PaymentImageUrl").HasColumnType("TEXT");
                b.Property<string>("PhoneNumber").HasColumnType("TEXT");
                b.Property<string>("Product_1").HasColumnType("TEXT");
                b.Property<string>("Product_2").HasColumnType("TEXT");
                b.Property<string>("Product_3").HasColumnType("TEXT");
                b.Property<string>("Product_4").HasColumnType("TEXT");
                b.Property<string>("Product_5").HasColumnType("TEXT");
                b.Property<string>("Product_6").HasColumnType("TEXT");
                b.Property<string>("Product_7").HasColumnType("TEXT");
                b.Property<string>("Product_8").HasColumnType("TEXT");
                b.Property<string>("Product_9").HasColumnType("TEXT");
                b.Property<string>("Product_10").HasColumnType("TEXT");
                b.Property<string>("RawCustomerInfo").IsRequired().HasColumnType("TEXT");
                b.Property<string>("RecipientName").HasColumnType("TEXT");
                b.Property<string>("Remark").HasColumnType("TEXT");
                b.Property<int?>("SourceMessageId").HasColumnType("INTEGER");
                b.Property<string>("Total").HasColumnType("TEXT");
                b.HasKey("Id");
                b.HasIndex("ConfirmationMessageId");
                b.HasIndex("CustomerId", "ConfirmedAt");
                b.HasIndex("SourceMessageId");
                b.ToTable("Orders");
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

            modelBuilder.Entity("MessengerLogger.Models.Order", b =>
            {
                b.HasOne("MessengerLogger.Models.Message", "ConfirmationMessage")
                 .WithMany()
                 .HasForeignKey("ConfirmationMessageId")
                 .OnDelete(DeleteBehavior.SetNull);

                b.HasOne("MessengerLogger.Models.Customer", "Customer")
                 .WithMany("Orders")
                 .HasForeignKey("CustomerId")
                 .OnDelete(DeleteBehavior.Cascade)
                 .IsRequired();

                b.HasOne("MessengerLogger.Models.Message", "SourceMessage")
                 .WithMany()
                 .HasForeignKey("SourceMessageId")
                 .OnDelete(DeleteBehavior.SetNull);

                b.Navigation("ConfirmationMessage");
                b.Navigation("Customer");
                b.Navigation("SourceMessage");
            });

            modelBuilder.Entity("MessengerLogger.Models.Customer", b =>
            {
                b.Navigation("Messages");
                b.Navigation("Orders");
            });
#pragma warning restore 612, 618
        }
    }
}
