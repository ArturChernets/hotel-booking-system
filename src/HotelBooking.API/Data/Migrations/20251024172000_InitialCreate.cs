using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelBooking.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    last_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                    table.CheckConstraint("CK_customers_phone_number", "phone_number IS NOT NULL AND phone_number != ''");
                });

            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    first_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    last_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    salary = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employees", x => x.id);
                    table.CheckConstraint("CK_Employee_Salary", "salary > 0");
                });

            migrationBuilder.CreateTable(
                name: "rooms",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    price = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "available"),
                    capacity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rooms", x => x.id);
                    table.CheckConstraint("CK_Room_Price", "price >= 0");
                    table.CheckConstraint("CK_Room_Capacity", "capacity > 0");
                });

            migrationBuilder.CreateTable(
                name: "bookings",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    start_date = table.Column<DateTime>(type: "date", nullable: false),
                    end_date = table.Column<DateTime>(type: "date", nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "active"),
                    customer_id = table.Column<int>(type: "int", nullable: false),
                    room_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bookings", x => x.id);
                    table.CheckConstraint("CK_Booking_EndDate", "end_date >= start_date");
                    table.ForeignKey(
                        name: "FK_bookings_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_bookings_rooms_room_id",
                        column: x => x.room_id,
                        principalTable: "rooms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "employee_room",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    employee_id = table.Column<int>(type: "int", nullable: false),
                    room_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_employee_room", x => x.id);
                    table.ForeignKey(
                        name: "FK_employee_room_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_employee_room_rooms_room_id",
                        column: x => x.room_id,
                        principalTable: "rooms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "payments",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    amount = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    payment_date = table.Column<DateTime>(type: "date", nullable: false),
                    payment_method = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    booking_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payments", x => x.id);
                    table.CheckConstraint("CK_Payment_Amount", "amount > 0");
                    table.ForeignKey(
                        name: "FK_payments_bookings_booking_id",
                        column: x => x.booking_id,
                        principalTable: "bookings",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "email", "first_name", "last_name", "phone_number" },
                values: new object[,]
                {
                    { 1, "john.doe@example.com", "John", "Doe", "+380123456789" },
                    { 2, "anna.smith@example.com", "Anna", "Smith", "+380123456788" },
                    { 3, "mike.johnson@example.com", "Mike", "Johnson", "+380123456787" }
                });

            migrationBuilder.InsertData(
                table: "employees",
                columns: new[] { "id", "email", "first_name", "last_name", "phone_number", "role", "salary" },
                values: new object[,]
                {
                    { 1, "sarah.wilson@hotel.com", "Sarah", "Wilson", "+380123456786", "Manager", 2500.00m },
                    { 2, "tom.brown@hotel.com", "Tom", "Brown", "+380123456785", "Receptionist", 1200.00m },
                    { 3, "lisa.taylor@hotel.com", "Lisa", "Taylor", "+380123456784", "Housekeeping", 900.00m }
                });

            migrationBuilder.InsertData(
                table: "rooms",
                columns: new[] { "id", "capacity", "price", "status", "type" },
                values: new object[,]
                {
                    { 1, 1, 50.00m, "available", "Single" },
                    { 2, 2, 80.00m, "available", "Double" },
                    { 3, 4, 150.00m, "available", "Suite" },
                    { 4, 1, 55.00m, "occupied", "Single" },
                    { 5, 2, 85.00m, "available", "Double" }
                });

            migrationBuilder.InsertData(
                table: "bookings",
                columns: new[] { "id", "customer_id", "end_date", "room_id", "start_date", "status" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 10, 3), 1, new DateTime(2025, 10, 1), "active" },
                    { 2, 2, new DateTime(2025, 10, 6), 2, new DateTime(2025, 10, 5), "active" },
                    { 3, 3, new DateTime(2025, 10, 12), 3, new DateTime(2025, 10, 10), "confirmed" }
                });

            migrationBuilder.InsertData(
                table: "employee_room",
                columns: new[] { "id", "employee_id", "room_id" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 2, 3 },
                    { 4, 3, 4 },
                    { 5, 3, 5 }
                });

            migrationBuilder.InsertData(
                table: "payments",
                columns: new[] { "id", "amount", "booking_id", "payment_date", "payment_method" },
                values: new object[,]
                {
                    { 1, 150.00m, 1, new DateTime(2025, 9, 23), "card" },
                    { 2, 80.00m, 2, new DateTime(2025, 9, 23), "cash" },
                    { 3, 300.00m, 3, new DateTime(2025, 9, 25), "card" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_bookings_customer_id",
                table: "bookings",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_bookings_end_date",
                table: "bookings",
                column: "end_date");

            migrationBuilder.CreateIndex(
                name: "IX_bookings_room_dates",
                table: "bookings",
                columns: new[] { "room_id", "start_date", "end_date" });

            migrationBuilder.CreateIndex(
                name: "IX_bookings_start_date",
                table: "bookings",
                column: "start_date");

            migrationBuilder.CreateIndex(
                name: "IX_bookings_status",
                table: "bookings",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_customers_email",
                table: "customers",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employee_room_employee_id",
                table: "employee_room",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_employee_room_employee_room",
                table: "employee_room",
                columns: new[] { "employee_id", "room_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employee_room_room_id",
                table: "employee_room",
                column: "room_id");

            migrationBuilder.CreateIndex(
                name: "IX_employees_email",
                table: "employees",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_employees_role",
                table: "employees",
                column: "role");

            migrationBuilder.CreateIndex(
                name: "IX_payments_booking_id",
                table: "payments",
                column: "booking_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_payments_payment_date",
                table: "payments",
                column: "payment_date");

            migrationBuilder.CreateIndex(
                name: "IX_rooms_status",
                table: "rooms",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_rooms_type",
                table: "rooms",
                column: "type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "employee_room");

            migrationBuilder.DropTable(
                name: "payments");

            migrationBuilder.DropTable(
                name: "employees");

            migrationBuilder.DropTable(
                name: "bookings");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "rooms");
        }
    }
}