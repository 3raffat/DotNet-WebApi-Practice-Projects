using Microsoft.EntityFrameworkCore;
using PROJ01.OrderSystem.Data;
using PROJ01.OrderSystem.Models;
using PROJ01.OrderSystem.Repositories.Abstraction;

namespace PROJ01.OrderSystem.Repositories.Implementation;



public sealed class OrderRepository(AppDbContext _context) : IRepository<Order>
{
    public async Task AddAsync(Order request, CancellationToken cancellation = default)
    {
        await _context.Orders.AddAsync(request, cancellation);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task UpdateAsync(Order request, CancellationToken cancellation = default)
    {
        var existingOrder = await _context.Orders.FindAsync(request.Id, cancellation);
        if (existingOrder is null)
            throw new KeyNotFoundException($"Order with Id {request.Id} not found.");

        _context.Entry(existingOrder).CurrentValues.SetValues(request);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task DeleteAsync(Guid requestId, CancellationToken cancellation = default)
    {
        var order = await _context.Orders.FindAsync(requestId, cancellation);
        if (order is null)
            throw new KeyNotFoundException($"Order with Id {requestId} not found.");

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task<Order?> GetByIdAsync(Guid requestId, CancellationToken cancellation = default)
    {
        return await _context.Orders.FindAsync(requestId, cancellation);
    }

    public async Task<List<Order>> GetListAsync(CancellationToken cancellation = default)
    {
        return await _context.Orders.ToListAsync(cancellation);
    }

    public async Task<bool> ExistsByNameAsync(string entityName, CancellationToken cancellation = default)
    {
        return false;
    }

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellation = default)
    {
        return await _context.Orders.AnyAsync(x => x.Id == id, cancellation);
    }
}