using M03.BuildingRESTFulAPI.Data;
using M03.BuildingRESTFulAPI.Requestes;
using M03.BuildingRESTFulAPI.Responses;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace M03.BuildingRESTFulAPI.Controllers;

[ApiController]
[Route("api/products")]
public class ProductController(ProductRepository repository) : ControllerBase
{
    private readonly ProductRepository _repository = repository;

    [HttpOptions]
    public IActionResult OptionsProducts()
    {
        Response.Headers.Append("Allow", "GET, HEAD, POST, PATCH, DELETE, OPTIONS");
        return NoContent();
    }

    [HttpHead("{productId:guid}")]
    public IActionResult HeadProduct(Guid productId)
    {
        return _repository.ExistsById(productId) ? Ok() : NotFound();
    }

    [HttpGet]
    public IActionResult GetPages(int page = 1, int pageSize = 1)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        int totalCount = _repository.GetProductsCount();
        var products = _repository.GetProductsPage(page, pageSize);

        var pagedResult = PagedResult<ProductResponse>.Create(
         ProductResponse.FromModels(products),
        totalCount,
        page,
        pageSize);

        return Ok(pagedResult);
    }

    [HttpGet("{productId:guid}", Name = "GetProductById")]
    public ActionResult<ProductResponse> GetProductById(Guid productId, bool includeReviews = false)
    {
        var product = _repository.GetProductById(productId);

        if (product is null)
            return NotFound($"Product with Id '{productId}' not found");

        List<ProductReview>? reviews = null;

        if (includeReviews == true)
        {
            reviews = _repository.GetProductReviews(productId);
        }

        return ProductResponse.FromModel(product, reviews);
    }

    [HttpPost]
    public IActionResult CreateProduct(CreateProductRequest request)
    {
        if (_repository.ExistsByName(request.Name))
            return Conflict($"A Product with the name {request.Name} already exists.");

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Price = request.Price
        };
        _repository.AddProduct(product);

        return CreatedAtRoute(routeName: nameof(GetProductById),
                       routeValues: new { productId = product.Id },
                       value: ProductResponse.FromModel(product));
    }

    [HttpPut("{productId:guid}")]
    public IActionResult Put(Guid productId, UpdateProductRequest request)
    {
        var product = _repository.GetProductById(productId);

        if (product is null)
            return NotFound($"Product with Id '{productId}' not found");
        product.Name = request.Name;
        product.Price = request.Price ?? 0;

        var succeeded = _repository.UpdateProduct(product);

        if (!succeeded)
            return StatusCode(500, "Failed to update product");

        return NoContent();
    }

    [HttpPatch("{productId:guid}")]
    public IActionResult Patch(Guid productId, JsonPatchDocument<UpdateProductRequest> patchDocument)
    {

        if (patchDocument is null)
            return BadRequest("Invalid patch document");

        var product = _repository.GetProductById(productId);

        if (product is null)
            return NotFound($"Product with Id '{productId}' not found");

        var UpdateModel = new UpdateProductRequest
        {
            Name = product.Name,
            Price = product.Price
        };

        patchDocument.ApplyTo(UpdateModel);

        product.Price = UpdateModel.Price ?? 0;

        var succeeded = _repository.UpdateProduct(product);

        if (!succeeded)
            return StatusCode(500, "Failed to update product");

        return NoContent();
    }
}