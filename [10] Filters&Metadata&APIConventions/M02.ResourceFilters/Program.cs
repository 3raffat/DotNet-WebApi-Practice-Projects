
using M02.ResourceFilters.Filter;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(op =>
{
    op.Filters.Add<TenantValidationFilter>(); //Global filter Registeration
});

var app = builder.Build();

app.MapControllers();

app.Run();
