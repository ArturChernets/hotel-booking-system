using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HotelBooking.API.Models.Entities;

namespace HotelBooking.API.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("employees", table => 
            {
                table.HasCheckConstraint("CK_Employee_Salary", "[salary] > 0");
            });

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            builder.Property(e => e.FirstName)
                .HasColumnName("first_name")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.LastName)
                .HasColumnName("last_name")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.Email)
                .HasColumnName("email")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.PhoneNumber)
                .HasColumnName("phone_number")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(e => e.Role)
                .HasColumnName("role")
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(e => e.Salary)
                .HasColumnName("salary")
                .HasPrecision(10, 2)
                .IsRequired();

            builder.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("IX_employees_email");
            builder.HasIndex(e => e.Role)
                .HasDatabaseName("IX_employees_role");

            builder.HasMany(e => e.EmployeeRooms)
                .WithOne(er => er.Employee)
                .HasForeignKey(er => er.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Employee("Sarah", "Wilson", "sarah.wilson@hotel.com", "+380123456786", "Manager", 2500.00m) { Id = 1 },
                new Employee("Tom", "Brown", "tom.brown@hotel.com", "+380123456785", "Receptionist", 1200.00m) { Id = 2 },
                new Employee("Lisa", "Taylor", "lisa.taylor@hotel.com", "+380123456784", "Housekeeping", 900.00m) { Id = 3 }
            );
        }
    }
}