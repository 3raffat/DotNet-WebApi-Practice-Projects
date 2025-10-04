using M03.CachingHybrid.Data;
using M03.CachingHybrid.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IProductService, ProductService>();
// L2
builder.Services.AddStackExchangeRedisCache(_options =>
{
    _options.Configuration = builder.Configuration.GetConnectionString("Redis");
    _options.InstanceName = "M03:";
});
//L3
builder.Services.AddDistributedSqlServerCache(_options =>
{
    _options.ConnectionString = builder.Configuration.GetConnectionString("SQLCache");
    _options.SchemaName = "dbo";
    _options.TableName = "CacheEntries";
});
builder.Services.AddHybridCache(_options =>
{
    _options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(10), // l3 l2 
        LocalCacheExpiration = TimeSpan.FromSeconds(30), //l1
    };
});
builder.Services.AddDbContext<AppDbContext>(_options =>
{
    _options.UseSqlite("Data Source = product.db");
});
var app = builder.Build();

app.MapControllers();

app.Run();
