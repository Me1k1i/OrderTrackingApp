using OrderTracking.Diagnostics;
using System.Text.Json.Serialization;
using OrderTracking.BLL;
using OrderTracking.Controllers;
using Microsoft.EntityFrameworkCore;
using OrderTracking.DAL;
using RabbitMQ.Client;
using OrderTracking.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOrderTracing(builder.Configuration);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddScoped<OrderService>();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")));
builder.Services.AddSingleton<IConnectionFactory>(_ =>
{
    var factory = new ConnectionFactory { AutomaticRecoveryEnabled = false };
    builder.Configuration.GetRequiredSection("RabbitMQ").Bind(factory);
    return factory;
});

builder.Services.AddSingleton<OrderSubscriptions>();
builder.Services.AddSingleton<OrderPublisher>();
builder.Services.AddHostedService<OrderConsumer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();

    if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("SeedDemoOrders"))
    {
        await OrderSeeder.SeedAsync(dbContext);
    }
}

app.UseExceptionHandler();
app.MapControllers();
app.Run();
