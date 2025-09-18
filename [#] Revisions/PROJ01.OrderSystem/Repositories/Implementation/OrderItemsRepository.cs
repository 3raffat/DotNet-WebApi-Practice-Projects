using Microsoft.EntityFrameworkCore;
using PROJ01.OrderSystem.Data;
using PROJ01.OrderSystem.Models;
using PROJ01.OrderSystem.Repositories.Abstraction;

namespace PROJ01.OrderSystem.Repositories.Implementation;


public sealed class OrderItemsRepository(AppDbContext _context) : IRepository<OrderItem>
{
    public async Task AddAsync(OrderItem request, CancellationToken cancellation = default)
    {
        await _context.OrderItems.AddAsync(request, cancellation);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task UpdateAsync(OrderItem request, CancellationToken cancellation = default)
    {
        var existingOrder = await _context.OrderItems.FindAsync(request.Id, cancellation);
        if (existingOrder is null)
            throw new KeyNotFoundException($"Order with Id {request.Id} not found.");

        _context.Entry(existingOrder).CurrentValues.SetValues(request);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task DeleteAsync(Guid requestId, CancellationToken cancellation = default)
    {
        var order = await _context.OrderItems.FindAsync(requestId, cancellation);
        if (order is null)
            throw new KeyNotFoundException($"Order with Id {requestId} not found.");

        _context.OrderItems.Remove(order);
        await _context.SaveChangesAsync(cancellation);
    }

    public async Task<OrderItem?> GetByIdAsync(Guid requestId, CancellationToken cancellation = default)
    {
        return await _context.OrderItems.FindAsync(requestId, cancellation);
    }

    public async Task<List<OrderItem>> GetListAsync(CancellationToken cancellation = default)
    {
        return await _context.OrderItems.ToListAsync(cancellation);
    }

    public async Task<bool> ExistsByNameAsync(string entityName, CancellationToken cancellation = default)
    {
        return false;
    }

    public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellation = default)
    {
        return await _context.OrderItems.AnyAsync(x => x.Id == id, cancellation);
    }
}