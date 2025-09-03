var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();




app.MapGet("/products", () =>
{
    return Results.Ok(new[]{
            "Product1","Product2"
        });
});
app.MapGet("/route-table", (IServiceProvider _Services) =>
{
    var endpoints = _Services.GetRequiredService<EndpointDataSource>().Endpoints.Select(x => x.DisplayName);
    return endpoints;
});
app.MapControllers();
app.Run();
