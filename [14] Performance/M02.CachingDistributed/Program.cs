using M02.CachingDistributed.Data;
using M02.CachingDistributed.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddStackExchangeRedisCache(_options =>
{
    _options.Configuration = builder.Configuration.GetConnectionString("Redis");
    _options.InstanceName = "M02";
});

builder.Services.AddDbContext<AppDbContext>(_options =>
{
    _options.UseSqlite("Data Source = product.db");
});
var app = builder.Build();

app.MapControllers();

app.Run();
