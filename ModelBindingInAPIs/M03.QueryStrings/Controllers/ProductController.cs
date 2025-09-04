using Microsoft.AspNetCore.Mvc;
using M03.QueryStrings.Models;

[ApiController]
public class ProductController : ControllerBase
{

    [HttpGet("product-controller")]
    public IActionResult Get(int page, int pageSize)
    {
        return Ok($"Showing {pageSize} items for page # {page}");
    }

    [HttpGet("product-controller-complex-query")]
    public IActionResult GetComplextQuery([FromQuery] SearchRequest searchRequest)
    {
        return Ok(searchRequest);
    }
    [HttpGet("product-controller-array")]
    public IActionResult GetComplexQuery([FromQuery] Guid[] ids)
    {
        return Ok(ids);
    }

    [HttpGet("date-range-controller")]
    public IActionResult GetComplexQuery(DateRangeQuery dateRange)
    {
        return Ok(dateRange);
    }
}