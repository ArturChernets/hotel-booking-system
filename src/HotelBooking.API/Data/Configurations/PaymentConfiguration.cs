using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("payments", table => 
            {
                table.HasCheckConstraint("CK_Payment_Amount", "[amount] > 0");
            });

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(p => p.Amount)
                .HasColumnName("amount")
                .HasPrecision(8, 2)
                .IsRequired();

            builder.Property(p => p.PaymentDate)
                .HasColumnName("payment_date")
                .IsRequired();

            builder.Property(p => p.PaymentMethod)
                .HasColumnName("payment_method")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(p => p.BookingId)
                .HasColumnName("booking_id")
                .IsRequired();

            builder.HasIndex(p => p.PaymentDate)
                .HasDatabaseName("IX_payments_payment_date");
            builder.HasIndex(p => p.BookingId)
                .IsUnique()
                .HasDatabaseName("IX_payments_booking_id");

            builder.HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Payment(150.00m, new DateTime(2025, 9, 23), "card", 1) { Id = 1 },
                new Payment(80.00m, new DateTime(2025, 9, 23), "cash", 2) { Id = 2 },
                new Payment(300.00m, new DateTime(2025, 9, 25), "card", 3) { Id = 3 }
            );
        }
    }
}