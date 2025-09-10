
using M03.BuildingRESTFulAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProductRepository>();

var app = builder.Build();

// app.MapGet("/api/products", (ProductRepository _repository) =>
// {
//     /// Handles retrieving a list of products

//     return Results.Ok(_repository.GetProductsPage());
// }).WithName("GetProducts");

// app.MapGet("/api/products/{id:guid}", (Guid id, ProductRepository _repository) =>
// {
//     /// Handles retrieving a single product by its unique identifier
//     var product = _repository.GetProductById(id);
//     if (product is null)
//         return Results.NotFound($"Product with id {id} not found ");

//     return Results.Ok(product);
// }).WithName("GetProductById");

//Methods Reference

app.MapGet("/api/products", GetProducts);

IResult GetProducts(ProductRepository _repository)
{
    /// Handles retrieving a list of products

    return Results.Ok(_repository.GetProductsPage());
}
//
app.MapGet("/api/products/{id:guid}", GetProductById);

IResult GetProductById(Guid id, ProductRepository _repository)
{
    /// Handles retrieving a single product by its unique identifier
    var product = _repository.GetProductById(id);
    if (product is null)
        return Results.NotFound($"Product with id {id} not found ");

    return Results.Ok(product);
}

app.Run();
