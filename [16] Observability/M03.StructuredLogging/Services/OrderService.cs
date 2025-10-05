namespace M03.StructuredLogging.Services;

public class OrderService(ILogger<OrderService> _logger)
{
    public Task ProcessOrder(Guid orderId, Guid userId)
    {

        _logger.LogError("Failed to process order {OrderId} for user {UserId}", orderId, userId);


        return Task.CompletedTask;
    }
}