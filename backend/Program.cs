using Microsoft.EntityFrameworkCore;
using OrderTracking.DAL;
using RabbitMQ.Client;
using OrderTracking.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddScoped<OrderTracking.BLL.OrderService>();
builder.Services.AddExceptionHandler<OrderTracking.Controllers.ApiExceptionHandler>();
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
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
}

app.UseExceptionHandler();
app.MapControllers();
app.Run();
