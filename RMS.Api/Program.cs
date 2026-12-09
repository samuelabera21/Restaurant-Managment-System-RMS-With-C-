
using Microsoft.EntityFrameworkCore;
using RMS.Data;
using RMS.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Register controllers and OpenAPI.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure SQL Server database.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services.
builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<StaffService>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();

// Seed one default Manager account on startup if none exists in the database.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.StaffMembers.Any(s => s.Role == "Manager"))
    {
        db.StaffMembers.Add(new RMS.Data.Entities.StaffMember
        {
            FullName = "Manager",
            Role = "Manager",
            Shift = "Day Shift",
            IsActive = true
        });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
