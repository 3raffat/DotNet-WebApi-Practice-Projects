using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using M02.MinimalDataAnnotattions.Extensions;
using M02.MinimalDataAnnotattions.Requests;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(_options =>
{
    _options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.MapPost("/api/products", (CreateProductRequest _request) =>
{
    return Results.Created($"/api/products/{Guid.NewGuid()}", _request);
}).Validate<CreateProductRequest>();
app.Run();
