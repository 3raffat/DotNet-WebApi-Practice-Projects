using M01.CachingInMemory.Data;
using M01.CachingInMemory.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddMemoryCache(_options => _options.SizeLimit = 100); //To add cache service

builder.Services.AddDbContext<AppDbContext>(_options =>
{
    _options.UseSqlite("Data Source = product.db");
});
var app = builder.Build();

app.MapControllers();

app.Run();
