using Microsoft.AspNetCore.Mvc;

[ApiController]
public class ProductController : ControllerBase
{

    [HttpGet("product-controller")]
    public IActionResult Get([FromHeader(Name = "X-Api-Version")] string apiVersion)
    {
        return Ok($"Api version : {apiVersion}");
    }

}