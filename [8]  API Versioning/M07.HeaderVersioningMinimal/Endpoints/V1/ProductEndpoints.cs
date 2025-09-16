using Asp.Versioning;
using Asp.Versioning.Builder;
using M07.HeaderVersioningMinimal.Data;
using M07.HeaderVersioningMinimal.Responses.V1;
using Microsoft.AspNetCore.Http.HttpResults;

namespace M07.HeaderVersioningMinimal.Endpoints.V1;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpointsV1(this IEndpointRouteBuilder app, ApiVersionSet versionSet)
    {
        var productApi = app.MapGroup("/api/products")
        .WithApiVersionSet(versionSet)
        .HasApiVersion(new ApiVersion(1, 0));

        productApi.MapGet("{productId:guid}", GetProduct)
        .WithName("GetProductByIdV1");


        return productApi;
    }




    private static Results<Ok<ProductResponse>, NotFound<string>> GetProduct(Guid productId, HttpResponse response, ProductRepository repository)
    {
        response.Headers["Deprecation"] = "true";
        response.Headers["Sunset"] = "Wed, 11 sep 2025 23:59:59 GMT";
        response.Headers["Link"] = "</api/v2/products>; rel=\"successor-version\"";

        var product = repository.GetProductById(productId);

        if (product == null)
        {
            return TypedResults.NotFound($"Product with Id '{productId}' not found");
        }

        return TypedResults.Ok(ProductResponse.FromModel(product));
    }
}


