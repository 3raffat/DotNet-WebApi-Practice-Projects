using Microsoft.AspNetCore.Mvc;

[ApiController]
public class ProductController : ControllerBase
{

    [HttpGet("product-controller/{id}")]
    public IActionResult Get(int id)
    {
        return Ok(id);
    }

}