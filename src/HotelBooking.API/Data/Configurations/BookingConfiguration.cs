using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.ToTable("bookings", table => 
            {
                table.HasCheckConstraint("CK_Booking_EndDate", "[end_date] >= [start_date]");
            });

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(b => b.StartDate)
                .HasColumnName("start_date")
                .IsRequired();

            builder.Property(b => b.EndDate)
                .HasColumnName("end_date")
                .IsRequired();

            builder.Property(b => b.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValue("active")
                .IsRequired();

            builder.Property(b => b.CustomerId)
                .HasColumnName("customer_id")
                .IsRequired();

            builder.Property(b => b.RoomId)
                .HasColumnName("room_id")
                .IsRequired();

            builder.HasIndex(b => b.StartDate)
                .HasDatabaseName("IX_bookings_start_date");
            builder.HasIndex(b => b.EndDate)
                .HasDatabaseName("IX_bookings_end_date");
            builder.HasIndex(b => b.Status)
                .HasDatabaseName("IX_bookings_status");
            builder.HasIndex(b => new { b.RoomId, b.StartDate, b.EndDate })
                .HasDatabaseName("IX_bookings_room_dates");

            builder.HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Payment)
                .WithOne(p => p.Booking)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Booking(new DateTime(2025, 10, 1), new DateTime(2025, 10, 3), 1, 1, "active") { Id = 1 },
                new Booking(new DateTime(2025, 10, 5), new DateTime(2025, 10, 6), 2, 2, "active") { Id = 2 },
                new Booking(new DateTime(2025, 10, 10), new DateTime(2025, 10, 12), 3, 3, "confirmed") { Id = 3 }
            );
        }
    }
}