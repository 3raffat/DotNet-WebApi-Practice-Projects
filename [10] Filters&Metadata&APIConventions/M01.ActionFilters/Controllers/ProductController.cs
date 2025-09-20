using Microsoft.AspNetCore.Mvc;
using M01.ActionFilters.Filters;
namespace M01.ActionFilters.Controllers;

[ApiController]
[Route("api/products")]
[TrackActionTimeFilterV3]
public class ProductController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProduct()
    {
        return Ok(new[] { "Keyboard $45", "Mouse $23" });
    }
}