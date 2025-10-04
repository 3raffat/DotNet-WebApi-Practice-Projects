using M01.CachingInMemory.Data;
using M01.CachingInMemory.Models;
using M01.CachingInMemory.Requests;
using M01.CachingInMemory.Responses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace M01.CachingInMemory.Services;

public class ProductService(AppDbContext _context, IMemoryCache _cache) : IProductService
{
    private readonly string _CacheKey = "Products";
    public async Task<List<ProductResponse>> GetProductsAsync_Old()
    {
        if (_cache.TryGetValue(_CacheKey, out List<ProductResponse>? productsCach))
        {
            Console.WriteLine("cache visited");
            return productsCach!;
        }
        var entities = await _context.Products.ToListAsync();
        Console.WriteLine("DB visited");

        productsCach = entities?.Select(x => ProductResponse.FromModel(x)).ToList() ?? [];

        _cache.Set(_CacheKey, productsCach, new MemoryCacheEntryOptions
        {
            Size = 1,
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
        });

        return productsCach;
    }
    public async Task<List<ProductResponse>> GetProductsAsync()
    {

        return await _cache.GetOrCreate(_CacheKey, async entry =>
          {
              /// there  is no cache 

              entry.Size = 1;
              entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30);

              var entities = await _context.Products.ToListAsync();
              Console.WriteLine("DB visited");

              var prooductRespnse = entities?.Select(x => ProductResponse.FromModel(x)).ToList() ?? [];

              return prooductRespnse!;
          })!;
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

        _cache.Remove(_CacheKey);

        return ProductResponse.FromModel(product);
    }

    public async Task UpdateProductAsync(int productId, UpdateProductRequest request)
    {
        var existingProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId)
                                ?? throw new KeyNotFoundException("product not found");

        existingProduct.Name = request.Name;

        existingProduct.Price = request.Price;

        _cache.Remove(_CacheKey);

        await _context.SaveChangesAsync();

    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id)
                      ?? throw new KeyNotFoundException("product not found");

        _context.Products.Remove(product);

        _cache.Remove(_CacheKey);

        await _context.SaveChangesAsync();

    }
}
