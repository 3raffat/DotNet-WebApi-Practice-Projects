using PROJ01.OrderSystem.Models;

namespace PROJ01.OrderSystem.Repositories.Abstraction;

public interface IOrderRepository : IRepository<Order>
{

    Task RemoveRangeAsync(List<OrderItem> entities, CancellationToken cancellation = default);
}
