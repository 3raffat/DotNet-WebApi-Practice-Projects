using Microsoft.AspNetCore.Mvc;

namespace M02.ControllerArchitecture.Controllers;

[ApiController]
//[Route("api/[controller]")]
[Route("api/products")]
public class ProductController : ControllerBase
{
    [HttpGet("something")]
    public string Get()
    {
        return "Product #1 , price $3 ";
    }

}