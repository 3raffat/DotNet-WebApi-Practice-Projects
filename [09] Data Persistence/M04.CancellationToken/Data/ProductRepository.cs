using System.Threading.Tasks;
using M04.CancellationTokenBenefit.Interfaces;
using M04.CancellationTokenBenefit.Models;
using Microsoft.EntityFrameworkCore;

namespace M04.CancellationTokenBenefit.Data;



public class ProductRepository(AppDbContext context) : IProductRepository
{

    public async Task<int> GetProductsCountAsync(CancellationToken cancellation = default) =>
        await context.Products.CountAsync(cancellation);

    public async Task<List<Product>> GetProductsPageAsync(int page = 1, int pageSize = 10, CancellationToken cancellation = default)
    {
        var products = await context.Products.Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToListAsync(cancellation);

        return products;
    }

    public async Task<Product?> GetProductByIdAsync(Guid productId, CancellationToken cancellation = default)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == productId, cancellation);

        if (product is null)
            return null;

        return product;
    }

    public async Task<List<ProductReview>> GetProductReviewsAsync(Guid productId, CancellationToken cancellation = default)
    {
        return await context.ProductReviews.Where(r => r.ProductId == productId).ToListAsync(cancellation);
    }

    public async Task<ProductReview?> GetReviewAsync(Guid productId, Guid reviewId, CancellationToken cancellation = default)
    {
        return await context.ProductReviews.FirstOrDefaultAsync(r => r.ProductId == productId && r.Id == reviewId, cancellation);
    }

    public async Task<bool> AddProductAsync(Product product, CancellationToken cancellation = default)
    {
        context.Products.Add(product);

        return await context.SaveChangesAsync(cancellation) > 0;
    }

    public async Task<bool> AddProductReviewAsync(ProductReview review, CancellationToken cancellation = default)
    {
        if (!await context.Products.AnyAsync(p => p.Id == review.ProductId, cancellation))
            return false;

        context.ProductReviews.Add(review);

        return await context.SaveChangesAsync(cancellation) > 0;
    }

    public async Task<bool> UpdateProductAsync(Product updatedProduct, CancellationToken cancellation = default)
    {
        var existingProduct = await context.Products.FirstOrDefaultAsync(p => p.Id == updatedProduct.Id, cancellation);

        if (existingProduct == null)
            return false;

        existingProduct.Name = updatedProduct.Name;
        existingProduct.Price = updatedProduct.Price;

        return await context.SaveChangesAsync(cancellation) > 0;
    }

    public async Task<bool> DeleteProductAsync(Guid id, CancellationToken cancellation = default)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellation);

        if (product == null)
            return false;

        context.Products.Remove(product);

        return await context.SaveChangesAsync(cancellation) > 0;
    }
    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellation = default)
        => await context.Products.AnyAsync(p => p.Id == id, cancellation);

    public async Task<bool> ExistsByNameAsync(string? name, CancellationToken cancellation = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        return await context.Products.AnyAsync(p =>
        EF.Functions.Like(p.Name!.ToUpper(), name.ToUpper()), cancellation);
    }
}