
using Asp.Versioning;
using Asp.Versioning.Builder;
using M05.UrlPathVersionionMinimal.Data;
using M05.UrlPathVersionionMinimal.Responses.V2;
using Microsoft.AspNetCore.Http.HttpResults;

namespace M05.UrlPathVersionionMinimal.Endpoints.V2;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpointsV2(this IEndpointRouteBuilder app, ApiVersionSet apiVersionSet)
    {
        var productApi = app.
           MapGroup("/api/v{apiVersion:apiVersion}/products")
           .WithApiVersionSet(apiVersionSet)
           .HasApiVersion(new ApiVersion(2, 0));

        productApi.MapGet("{productId:guid}", GetProduct);

        return productApi;
    }

    private static Results<Ok<ProductResponse>, NotFound<string>> GetProduct(Guid productId, ProductRepository repository)
    {


        var product = repository.GetProductById(productId);

        if (product == null)
        {
            return TypedResults.NotFound($"Product with Id '{productId}' not found");
        }

        return TypedResults.Ok(ProductResponse.FromModel(product));
    }
}


