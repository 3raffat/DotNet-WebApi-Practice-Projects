using Microsoft.EntityFrameworkCore;
using PROJ01.OrderSystem.Data;
using PROJ01.OrderSystem.Models;
using PROJ01.OrderSystem.Repositories.Abstraction;

namespace PROJ01.OrderSystem.Repositories.Implementation;

public sealed class OrderRepository(AppDbContext _context) : IOrderRepository
{
    public async Task AddAsync(Order request, CancellationToken cancellation = default)
    {
        await _context.Orders.AddAsync(request, cancellation);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task UpdateAsync(Order request, CancellationToken cancellation = default)
    {
        _context.Update(request);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task DeleteAsync(Guid requestId, CancellationToken cancellation = default)
    {
        var order = await _context.Orders.FindAsync(requestId, cancellation);

        _context.Orders.Remove(order);

        await _context.SaveChangesAsync(cancellation);
    }

    public async Task<Order?> GetByIdAsync(Guid requestId, CancellationToken cancellation = default)
    {
        return await _context.Orders.Include(x => x.Items).ThenInclude(x => x.Product).FirstOrDefaultAsync(x => x.Id == requestId, cancellation);
    }

    public async Task<List<Order>> GetListAsync(CancellationToken cancellation = default)
    {
        return await _context.Orders.Include(x => x.Items).ThenInclude(x => x.Product).ToListAsync(cancellation);
    }

    public async Task<bool> ExistsByNameAsync(string entityName, CancellationToken cancellation = default)
    {
        return false;
    }

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellation = default)
    {
        return await _context.Orders.AnyAsync(x => x.Id == id, cancellation);
    }



    public async Task RemoveRangeAsync(List<OrderItem> entities, CancellationToken cancellation = default)
    {
        _context.OrderItems.RemoveRange(entities);
        await _context.SaveChangesAsync();
    }
}