namespace M04.EndpointGrouping.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder routeBuilder)
    {
        var productApi = routeBuilder.MapGroup("api/products");

        productApi.MapGet("/", GetProducts);

        productApi.MapPost("/", CreateProduct);

        productApi.MapPut("/{id}", UpdateProduct);

        productApi.MapDelete("/{id}", DeleteProduct);


        return productApi;
    }

    static IResult GetProducts() => Results.Ok();
    static IResult CreateProduct() => Results.Ok();
    static IResult UpdateProduct(Guid id) => Results.NoContent();
    static IResult DeleteProduct(Guid id) => Results.NoContent();

}