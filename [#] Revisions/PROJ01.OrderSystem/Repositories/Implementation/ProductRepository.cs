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
        _context.Products.Update(request);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task DeleteAsync(Guid requestId, CancellationToken cancellation = default)
    {
        var Product = await _context.Products.FindAsync(requestId, cancellation);

        _context.Products.Remove(Product);

        await _context.SaveChangesAsync(cancellation);
    }

    public async Task<Product?> GetByIdAsync(Guid requestId, CancellationToken cancellation = default)
    {
        return await _context.Products.FirstOrDefaultAsync(x => x.Id == requestId, cancellation);
    }

    public async Task<List<Product>> GetListAsync(CancellationToken cancellation = default)
    {
        return await _context.Products.ToListAsync(cancellation);
    }

    public async Task<bool> ExistsByNameAsync(string entityName, CancellationToken cancellation = default)
    {
        if (string.IsNullOrWhiteSpace(entityName))
            return false;

        return await _context.Products.AnyAsync(x => x.Name.ToLower() == entityName.ToLower(), cancellation);
    }

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellation = default)
    {
        return await _context.Products.AnyAsync(x => x.Id == id, cancellation);
    }


}