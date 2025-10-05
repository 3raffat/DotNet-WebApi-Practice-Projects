namespace M05.LoggingConfigurationExternal.Services;

public class OrderService(ILogger<OrderService> _logger)
{
    public Task ProcessOrder(Guid orderId)
    {

        _logger.LogTrace("Trace: Entering ProcessOrder method");

        _logger.LogDebug("Debug: Initializing order processing logic");

        _logger.LogInformation("Order {OrderId} processing started", orderId);

        _logger.LogWarning("Warning: Inventory low for item XYZ");

        _logger.LogError("Error: Failed to charge customer");

        _logger.LogCritical("Critical: Database unavailable, shutting down");

        return Task.CompletedTask;
    }
}