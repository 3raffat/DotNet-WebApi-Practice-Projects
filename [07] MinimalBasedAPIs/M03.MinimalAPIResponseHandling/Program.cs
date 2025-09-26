using M03.MinimalAPIResponseHandling.Data;
using M03.MinimalAPIResponseHandling.Models;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProductRepository>();

var app = builder.Build();

app.MapGet("/text", () => "Hello World");

app.MapGet("/json", () => new { massage = "Hello World" });

app.MapGet("/api/products-le-ir/{id:guid}", (Guid id, ProductRepository _repository) =>
{
    var product = _repository.GetProductById(id);

    return product is null
               ? Results.NotFound()
               : Results.Ok(product);
});

app.MapGet("/api/products-le-tr/{id:guid}", Results<Ok<Product>, NotFound> (Guid id, ProductRepository _repository) =>
{
    var product = _repository.GetProductById(id);

    return product is null
               ? TypedResults.NotFound()
               : TypedResults.Ok(product);
});

//Methods Reference
app.MapGet("/api/products-mr-ir/{id:guid}", GetProductByIdResults);
IResult GetProductByIdResults(Guid id, ProductRepository _repository)
{
    var product = _repository.GetProductById(id);

    return product is null
               ? Results.NotFound()
               : Results.Ok(product);
}

app.MapGet("/api/products-mr-tr/{id:guid}", GetProductByIdTypedResults);

static Results<Ok<Product>, NotFound> GetProductByIdTypedResults(Guid id, ProductRepository _repository)
{
    var product = _repository.GetProductById(id);

    return product is null
               ? TypedResults.NotFound()
               : TypedResults.Ok(product);
}
app.Run();
