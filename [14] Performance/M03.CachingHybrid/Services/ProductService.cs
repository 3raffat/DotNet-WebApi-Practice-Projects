using System.Text.Json;
using M03.CachingHybrid.Data;
using M03.CachingHybrid.Models;
using M03.CachingHybrid.Requests;
using M03.CachingHybrid.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Hybrid;

namespace M03.CachingHybrid.Services;

public class ProductService(AppDbContext _context, HybridCache _cache) : IProductService
{
    private readonly string _cacheKey = "Product";
    public async Task<List<ProductResponse>> GetProductsAsync()
    {


        return await _cache.GetOrCreateAsync(_cacheKey, async ct =>
        {

            var entities = await _context.Products.ToListAsync(ct);
            var products = entities.Select(x => ProductResponse.FromModel(x)).ToList();

            return products;
        }, tags: ["products-tag"]);
    }
    public async Task<ProductResponse?> GetProductByIdAsync(int productId)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId);
        return product is null ? null : ProductResponse.FromModel(product);
    }

    public async Task<ProductResponse> AddProductAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        await _cache.RemoveAsync(_cacheKey);
        await _cache.RemoveByTagAsync("products-tag");

        return ProductResponse.FromModel(product);
    }

    public async Task UpdateProductAsync(int productId, UpdateProductRequest request)
    {
        var existingProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId)
                                ?? throw new KeyNotFoundException("product not found");

        existingProduct.Name = request.Name;

        existingProduct.Price = request.Price;


        await _context.SaveChangesAsync();
        await _cache.RemoveAsync(_cacheKey);
        await _cache.RemoveByTagAsync("products-tag");


    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id)
                      ?? throw new KeyNotFoundException("product not found");

        _context.Products.Remove(product);


        await _context.SaveChangesAsync();
        await _cache.RemoveAsync(_cacheKey);
        await _cache.RemoveByTagAsync("products-tag");


    }


}
