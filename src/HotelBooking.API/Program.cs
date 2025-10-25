using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using HotelBooking.API.Data;
using HotelBooking.API.Data.Repositories.Interfaces;
using HotelBooking.API.Data.Repositories.Implementations;
using HotelBooking.API.Services.Interfaces;
using HotelBooking.API.Services.Implementations;
using HotelBooking.API.Profiles;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title = "Hotel Booking API", 
        Version = "v1"
    });
});

// Database Context з EnableRetryOnFailure
builder.Services.AddDbContext<HotelDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null);
    });
    options.EnableSensitiveDataLogging(false);
});

// Реєстрація репозиторіїв та сервісів
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeRoomRepository, EmployeeRoomRepository>();

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmployeeRoomService, EmployeeRoomService>();

builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddCors(options => options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hotel Booking API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Database initialization
try
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<HotelDbContext>();
    var logger = services.GetRequiredService<ILogger<Program>>();
    
    logger.LogInformation("🔄 Checking database connection...");
    
    // Перевірка підключення
    if (context.Database.CanConnect())
    {
        logger.LogInformation("✅ Database connection successful");
        
        // Створення таблиць
        var created = context.Database.EnsureCreated();
        if (created)
        {
            logger.LogInformation("✅ Database tables created successfully");
        }
        else
        {
            logger.LogInformation("ℹ️ Database tables already exist");
        }
    }
    else
    {
        logger.LogError("❌ Cannot connect to database");
        logger.LogInformation("Please check:");
        logger.LogInformation("1. Docker container is running: docker ps");
        logger.LogInformation("2. Database 'HotelBookingDb' exists");
        logger.LogInformation("3. Connection string is correct");
    }
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "❌ Database initialization failed");
}

Console.WriteLine("🚀 Hotel Booking API started successfully!");
Console.WriteLine("📖 Swagger available at: http://localhost:5232");
app.Run();