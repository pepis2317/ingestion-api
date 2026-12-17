using ingestion_api.Models;
using ingestion_api.Services;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);
builder.Services.AddDbContext<TkDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TkDbConnection"))
);

var redisConnection =
    builder.Configuration.GetConnectionString("RedisConnection")
    ?? throw new InvalidOperationException("Connection string 'RedisConnection' is missing");

builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
{
    var options = ConfigurationOptions.Parse(redisConnection);
    return ConnectionMultiplexer.Connect(options);
});

builder.Services.AddSingleton<ICacheService, CacheService>();
builder.Services.AddScoped(typeof(ItemsCsvIngester<>));
builder.Services.AddScoped(typeof(SalesRepsCsvIngester<>));
builder.Services.AddScoped(typeof(CustomersCsvIngester<>));
builder.Services.AddScoped(typeof(InvoicesCsvIngester<>));
builder.Services.AddScoped(typeof(GetItems<>));
builder.Services.AddScoped(typeof(GetCustomers<>));
builder.Services.AddScoped(typeof(GetSalesReps<>));
builder.Services.AddScoped(typeof(GetInvoices<>));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
