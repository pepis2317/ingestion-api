using ingestion_api.Models;
using ingestion_api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Scoped);
builder.Services.AddDbContext<TkDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TkDbConnection"))
);
builder.Services.AddScoped<ItemsCsvIngester<TkDbContext>>();
builder.Services.AddScoped<SalesRepsCsvIngester<TkDbContext>>();
builder.Services.AddScoped<CustomersCsvIngester<TkDbContext>>();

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
