using Microsoft.AspNetCore.Mvc;
using M03.QueryStrings.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();


app.MapGet("/product-minimal", (int page, int pageSize) =>
{
    return Results.Ok($"Showing {pageSize} items for page # {page}");
});

app.MapGet("/product-minimal-1", ([FromQuery(Name = "page")] int p, [FromQuery(Name = "pageSize")] int ps) =>
{
    return Results.Ok($"Showing {p} items for page # {ps}");
});

app.MapGet("/product-minimal-asparameters", ([AsParameters] SearchRequest SearchRequest) =>
{
    return Results.Ok(SearchRequest);
});

app.MapGet("/product-minimal-array", ([FromQuery] Guid[] ids) =>
{
    return Results.Ok(ids);
});

app.MapGet("/date-range-minimal", (DateRangeQuery dateRange) =>
{
    return Results.Ok(dateRange);
});

app.MapControllers();
app.Run();


public class SearchRequest
{
    public string query { get; set; }
    public int page { get; set; }
    public int pageSize { get; set; }

}