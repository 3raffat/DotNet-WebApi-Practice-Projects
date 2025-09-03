
using Microsoft.AspNetCore.Mvc;

namespace M01.RoutingBasics.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{

    [HttpGet("all")]
    public IActionResult GetProducts()
    {
        return Ok(new[]{
            "Product1 controller ","Product2 controller "
        });
    }

}