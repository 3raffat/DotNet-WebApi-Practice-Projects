using M02.ResourceFilters.Filter;
using Microsoft.AspNetCore.Mvc;

namespace M02.ResourceFilters.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProduct()
    {
        return Ok(new[] { "Keyboard $45", "Mouse $23" });
    }
}