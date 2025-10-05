using M03.StructuredLogging.Services;
using Microsoft.AspNetCore.Mvc;

namespace M03.StructuredLogging.Controllers;

[ApiController]
[Route("api/orders")]
public class OrderController(OrderService _service) : ControllerBase
{
    [HttpPost("{orderId:guid}/process")]
    public IActionResult Process(Guid orderId)
    {
        var userId = Guid.Parse("fb825b22-be3f-4dfe-91eb-66bafd8e9025");
        _service.ProcessOrder(orderId, userId);
        return Ok(new
        {
            OrderId = orderId,
            Status = "Processed"
        });
    }
}