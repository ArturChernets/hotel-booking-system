using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Configurations
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("rooms", table => 
            {
                table.HasCheckConstraint("CK_Room_Price", "[price] >= 0");
                table.HasCheckConstraint("CK_Room_Capacity", "[capacity] > 0");
            });

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(r => r.Type)
                .HasColumnName("type")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(r => r.Price)
                .HasColumnName("price")
                .HasPrecision(8, 2)
                .IsRequired();

            builder.Property(r => r.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .HasDefaultValue("available")
                .IsRequired();

            builder.Property(r => r.Capacity)
                .HasColumnName("capacity")
                .IsRequired();

            builder.HasIndex(r => r.Type)
                .HasDatabaseName("IX_rooms_type");
            builder.HasIndex(r => r.Status)
                .HasDatabaseName("IX_rooms_status");

            builder.HasMany(r => r.Bookings)
                .WithOne(b => b.Room)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.EmployeeRooms)
                .WithOne(er => er.Room)
                .HasForeignKey(er => er.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Room("Single", 50.00m, 1, "available") { Id = 1 },
                new Room("Double", 80.00m, 2, "available") { Id = 2 },
                new Room("Suite", 150.00m, 4, "available") { Id = 3 },
                new Room("Single", 55.00m, 1, "occupied") { Id = 4 },
                new Room("Double", 85.00m, 2, "available") { Id = 5 }
            );
        }
    }
}