using Microsoft.AspNetCore.Mvc;
using M06.BodyBinding.Requests;

[ApiController]
public class ProductController : ControllerBase
{

    [HttpPost("product-controller")]
    public IActionResult Get([FromBody] ProductRequest request)
    {
        return Ok($"product {request.Name} with price {request.Price}");
    }


}