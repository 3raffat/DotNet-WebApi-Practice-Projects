using Microsoft.AspNetCore.Http.HttpResults;
using M04.CancellationTokenBenefit.Models;
using M04.CancellationTokenBenefit.Data;
using M04.CancellationTokenBenefit.Responses;
using M04.CancellationTokenBenefit.Requests;
using System.Threading.Tasks;
using M04.CancellationTokenBenefit.Interfaces;

namespace M04.CancellationTokenBenefit.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var productApi = app.MapGroup("/api/products");

        productApi.MapGet("", GetPaged);
        productApi.MapGet("{productId:guid}", GetProductById).WithName(nameof(GetProductById));
        productApi.MapPost("", CreateProduct);
        productApi.MapPost("{productId:guid}/reviews", CreateProductReview);
        productApi.MapPut("{productId:guid}", Put);
        productApi.MapDelete("{productId:guid}", Delete);
        productApi.MapGet("test-cancel", TestCancellation);

        return productApi;
    }
    private static async Task<IResult> TestCancellation(CancellationToken cancellation = default)
    {
        try
        {
            for (int i = 1; i <= 10; i++)
            {
                // كل ثانية يشيك إذا في إلغاء
                cancellation.ThrowIfCancellationRequested();

                Console.WriteLine($"⏳ Step {i}...");
                await Task.Delay(1000, cancellation);
            }

            return Results.Ok("✅ Finished without cancellation");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("⚠️ Request was cancelled by the client!");
            return Results.BadRequest("Request was cancelled");
        }
    }

    private static async Task<IResult> GetPaged(
        IProductRepository repository,
        int page = 1,
        int pageSize = 10, CancellationToken cancellation = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        int totalCount = await repository.GetProductsCountAsync(cancellation);

        var products = await repository.GetProductsPageAsync(page, pageSize, cancellation);

        var pagedResult = PagedResult<ProductResponse>.Create(
            ProductResponse.FromModels(products),
            totalCount,
            page,
            pageSize);

        return Results.Ok(pagedResult);
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound<string>>> GetProductById(
        Guid productId,
        IProductRepository repository,
        bool includeReviews = false, CancellationToken cancellation = default)
    {
        var product = await repository.GetProductByIdAsync(productId, cancellation);

        if (product is null)
            return TypedResults.NotFound($"Product with Id '{productId}' not found");

        List<ProductReview>? reviews = null;

        if (includeReviews)
        {
            reviews = await repository.GetProductReviewsAsync(productId, cancellation);
        }

        return TypedResults.Ok(ProductResponse.FromModel(product, reviews));
    }

    private static async Task<IResult> CreateProduct(CreateProductRequest request, IProductRepository repository, CancellationToken cancellation = default)
    {
        if (await repository.ExistsByNameAsync(request.Name, cancellation))
            return Results.Conflict($"A product with the name '{request.Name}' already exists.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Price = request.Price
        };

        await repository.AddProductAsync(product, cancellation);

        return Results.CreatedAtRoute(routeName: nameof(GetProductById),
                              routeValues: new { productId = product.Id },
                              value: ProductResponse.FromModel(product));
    }

    private static async Task<IResult> CreateProductReview(
        Guid productId,
        CreateProductReviewRequest request,
        IProductRepository repository, CancellationToken cancellation = default)
    {
        if (!await repository.ExistsByIdAsync(productId, cancellation))
            return Results.NotFound($"Product with Id '{productId}' not found");

        var productReview = new ProductReview
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Reviewer = request.Reviewer,
            Stars = request.Stars
        };

        await repository.AddProductReviewAsync(productReview, cancellation);

        return Results.Created(
                $"/api/products/{productId}/reviews/{productReview.Id}",
                ProductReviewResponse.FromModel(productReview)
        );
    }

    private static async Task<IResult> Put(Guid productId, UpdateProductRequest request, IProductRepository repository, CancellationToken cancellation = default)
    {
        var product = await repository.GetProductByIdAsync(productId, cancellation);

        if (product is null)
            return Results.NotFound($"Product with Id '{productId}' not found");

        product.Name = request.Name;
        product.Price = request.Price ?? 0;

        var succeeded = await repository.UpdateProductAsync(product, cancellation);

        if (!succeeded)
            return Results.StatusCode(500);

        return Results.NoContent();
    }

    private static async Task<IResult> Delete(Guid productId, IProductRepository repository, CancellationToken cancellation = default)
    {
        if (!await repository.ExistsByIdAsync(productId, cancellation))
            return Results.NotFound($"Product with Id '{productId}' not found");

        var succeeded = await repository.DeleteProductAsync(productId, cancellation);

        if (!succeeded)
            return Results.StatusCode(500);

        return Results.NoContent();
    }
}