using System.Runtime.Versioning;
using Microsoft.AspNetCore.Mvc;
using M03.ResultFilters.Filters;
namespace M03.ResultFilters.Controllers;

[ApiController]
[Route("api/products")]
[EnvelopeResultFilter]
public class ProductController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProduct()
    {
        return Ok(new[] { "Keyboard $45", "Mouse $23" });
    }
}