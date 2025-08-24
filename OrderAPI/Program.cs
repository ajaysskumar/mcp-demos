using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OrderAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Keep using the template OpenAPI helper (AddOpenApi) while also enabling Controllers and Swagger
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the OrdersDbContext with an in-memory database for demo purposes
builder.Services.AddDbContext<OrderAPI.Data.OrdersDbContext>(options =>
    options.UseInMemoryDatabase("OrdersDb"));

var app = builder.Build();

// Ensure DB is created and seeded
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderAPI.Data.OrdersDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
