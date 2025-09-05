using System.Runtime.Intrinsics.X86;
using Microsoft.AspNetCore.Mvc;
using M06.BodyBinding.Requests;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();


app.MapPost("/product-minimal", ([FromBody] ProductRequest request) =>
{
    return Results.Ok($"product {request.Name} with price {request.Price}");
});

app.MapControllers();
app.Run();

