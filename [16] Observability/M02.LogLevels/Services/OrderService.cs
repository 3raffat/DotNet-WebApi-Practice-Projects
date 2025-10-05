namespace M02.LogLevels.Services;

public class OrderService(ILogger<OrderService> _logger)
{
    public Task ProcessOrder(Guid orderId)
    {
        _logger.LogInformation("Order {OrderId} processing started", orderId);
        // _logger.Log(LogLevel.Information, "Order {OrderId} processing started", orderId);

        _logger.LogTrace("Trace: Entering ProcessOrder method");

        _logger.LogDebug("Debug: Initializing order processing logic");

        _logger.LogWarning("Warning: Inventory low for item XYZ");

        _logger.LogError("Error: Failed to charge customer");

        _logger.LogCritical("Critical: Database unavailable, shutting down");

        return Task.CompletedTask;
    }
}