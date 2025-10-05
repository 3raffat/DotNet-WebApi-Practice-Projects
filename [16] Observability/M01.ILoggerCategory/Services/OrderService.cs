namespace M01.ILoggerCategory.Services;

public class OrderService(ILogger<OrderService> _logger)
{
    public Task ProcessOrder(Guid orderId)
    {
        _logger.LogInformation("Order {OrderId} processing started", orderId);
        return Task.CompletedTask;
    }
}