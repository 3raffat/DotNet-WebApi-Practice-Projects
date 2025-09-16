
using Asp.Versioning;
using Asp.Versioning.Builder;
using M05.UrlPathVersionionMinimal.Data;
using M05.UrlPathVersionionMinimal.Responses.V1;
using Microsoft.AspNetCore.Http.HttpResults;

namespace M05.UrlPathVersionionMinimal.Endpoints.V1;


public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpointsV1(this IEndpointRouteBuilder app, ApiVersionSet apiVersionSet)
    {
        var defaultApi = app
        .MapGroup("/api/products")
        .WithApiVersionSet(apiVersionSet)
        .HasApiVersion(new ApiVersion(1, 0));

        var productApi =
         app.MapGroup("/api/v{apiVersion:apiVersion}/products")
        .WithApiVersionSet(apiVersionSet)
        .HasApiVersion(new ApiVersion(1, 0));


        defaultApi.MapGet("{productId:guid}", GetProductById).WithName("GetProductByIdDefault");

        productApi.MapGet("{productId:guid}", GetProductById).WithName("GetProductById");

        return productApi;
    }



    private static Results<Ok<ProductResponse>, NotFound<string>> GetProductById(Guid productId, HttpResponse response, ProductRepository repository)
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


