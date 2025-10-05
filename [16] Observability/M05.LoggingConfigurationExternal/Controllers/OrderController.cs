using M05.LoggingConfigurationExternal.Services;
using Microsoft.AspNetCore.Mvc;

namespace M05.LoggingConfigurationExternal.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController(OrderService _service) : ControllerBase
{
    [HttpPost("{orderId:guid}/process")]
    public IActionResult Process(Guid orderId)
    {
        _service.ProcessOrder(orderId);
        return Ok(new
        {
            OrderId = orderId,
            Status = "Processed"
        });
    }
}