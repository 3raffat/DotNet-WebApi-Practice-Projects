using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using M02.MinimalDataAnnotattions.Filters;
using M02.MinimalDataAnnotattions.Requests;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(_options =>
{
    _options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.MapPost("/api/products", (CreateProductRequest? request) =>
{
    return Results.Created($"/api/products/{Guid.NewGuid()}", request);
}).AddEndpointFilter<ValidationFilter<CreateProductRequest>>();

app.Run();
