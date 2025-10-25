using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Configurations
{
    public class EmployeeRoomConfiguration : IEntityTypeConfiguration<EmployeeRoom>
    {
        public void Configure(EntityTypeBuilder<EmployeeRoom> builder)
        {
            builder.ToTable("employee_room");

            builder.HasKey(er => er.Id);

            builder.Property(er => er.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(er => er.EmployeeId)
                .HasColumnName("employee_id")
                .IsRequired();

            builder.Property(er => er.RoomId)
                .HasColumnName("room_id")
                .IsRequired();

            builder.HasIndex(er => new { er.EmployeeId, er.RoomId })
                .IsUnique()
                .HasDatabaseName("IX_employee_room_employee_room");
            builder.HasIndex(er => er.EmployeeId)
                .HasDatabaseName("IX_employee_room_employee_id");
            builder.HasIndex(er => er.RoomId)
                .HasDatabaseName("IX_employee_room_room_id");

            builder.HasOne(er => er.Employee)
                .WithMany(e => e.EmployeeRooms)
                .HasForeignKey(er => er.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(er => er.Room)
                .WithMany(r => r.EmployeeRooms)
                .HasForeignKey(er => er.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new EmployeeRoom(1, 1) { Id = 1 },
                new EmployeeRoom(1, 2) { Id = 2 },
                new EmployeeRoom(2, 3) { Id = 3 },
                new EmployeeRoom(3, 4) { Id = 4 },
                new EmployeeRoom(3, 5) { Id = 5 }
            );
        }
    }
}