namespace M04.LoggingProviders.Services;

public class OrderService(ILogger<OrderService> _logger)
{
    public Task ProcessOrder(Guid orderId, Guid userId)
    {
        // _logger.LogError($"Failed to process order {orderId} for user {userId}"); // Unstructured

        _logger.LogError("Failed to process order {OrderId} for user {UserId}", orderId, userId); // Structured


        return Task.CompletedTask;
    }
}