using M04.ContentNegotiation.Data;
using M04.ContentNegotiation.Responses;
using Microsoft.AspNetCore.Mvc;

namespace M04.ContentNegotiation.Controllers;

[Route("api/products")]
public class ProductController(ProductRepository repository) : ControllerBase
{
    private readonly ProductRepository _repository = repository;

    [HttpGet("{productId}")]
    [Produces("application/json", "application/xml")]
    public ActionResult<ProductResponse> GetProduct(Guid productId)
    {
        var product = _repository.GetProductById(productId);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(ProductResponse.FromModel(product));
    }


}