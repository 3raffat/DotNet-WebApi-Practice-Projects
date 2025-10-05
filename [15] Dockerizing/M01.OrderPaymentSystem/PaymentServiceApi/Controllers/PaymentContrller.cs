using Microsoft.AspNetCore.Mvc;
using PaymentServiceApi.Requests;

namespace PaymentServiceApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PaymentContrller : ControllerBase
{
    [HttpPost("process")]
    public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequest request)
    {
        await Task.Delay(Random.Shared.Next(100, 500));

        var success = Random.Shared.NextDouble() > 0.001;

        if (!success)
            return StatusCode(502, new { massage = "Payment processing Failed" });

        return Ok(new
        {
            TransactionId = $"txn_{Guid.NewGuid():N}"[..8],
            Success = true
        });
    }
}