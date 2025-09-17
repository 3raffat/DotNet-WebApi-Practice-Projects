using Microsoft.EntityFrameworkCore;
using PROJ01.OrderSystem.Data;
using PROJ01.OrderSystem.Models;
using PROJ01.OrderSystem.Repositories.Abstraction;


namespace PROJ01.ProductSystem.Repositories.Implementation;

public sealed class ProductRepository(AppDbContext _context) : IRepository<Product>
{
    public async Task AddAsync(Product request, CancellationToken cancellation = default)
    {
        await _context.Products.AddAsync(request, cancellation);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task UpdateAsync(Product request, CancellationToken cancellation = default)
    {
        var existingProduct = await _context.Products.FindAsync(request.Id, cancellation);
        if (existingProduct is null)
            throw new KeyNotFoundException($"Product with Id {request.Id} not found.");

        _context.Entry(existingProduct).CurrentValues.SetValues(request);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task DeleteAsync(Guid requestId, CancellationToken cancellation = default)
    {
        var Product = await _context.Products.FindAsync(requestId, cancellation);
        if (Product is null)
            throw new KeyNotFoundException($"Product with Id {requestId} not found.");

        _context.Products.Remove(Product);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task<Product?> GetByIdAsync(Guid requestId, CancellationToken cancellation = default)
    {
        return await _context.Products.FindAsync(requestId, cancellation);
    }

    public async Task<List<Product>> GetListAsync(CancellationToken cancellation = default)
    {
        return await _context.Products.ToListAsync(cancellation);
    }
}