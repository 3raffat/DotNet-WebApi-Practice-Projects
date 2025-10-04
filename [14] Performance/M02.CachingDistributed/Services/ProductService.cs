using System.Text.Json;
using M02.CachingDistributed.Data;
using M02.CachingDistributed.Models;
using M02.CachingDistributed.Requests;
using M02.CachingDistributed.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace M02.CachingDistributed.Services;

public class ProductService(AppDbContext _context, IDistributedCache _cache) : IProductService
{
    private readonly string _cacheKey = "Product";
    public async Task<List<ProductResponse>> GetProductsAsync()
    {
        var cachedData = await _cache.GetStringAsync(_cacheKey);

        if (cachedData is not null)
        {
            Console.WriteLine("cached data");
            return JsonSerializer.Deserialize<List<ProductResponse>>(cachedData)!;
        }

        Console.WriteLine("database data");

        var entities = await _context.Products.ToListAsync();

        var products = entities.Select(x => ProductResponse.FromModel(x)).ToList();

        var JsonData = JsonSerializer.Serialize(products);

        var opions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1),

        };
        await _cache.SetStringAsync(_cacheKey, JsonData, opions);

        return products;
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

    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id)
                      ?? throw new KeyNotFoundException("product not found");

        _context.Products.Remove(product);


        await _context.SaveChangesAsync();

        await _cache.RemoveAsync(_cacheKey);

    }


}
