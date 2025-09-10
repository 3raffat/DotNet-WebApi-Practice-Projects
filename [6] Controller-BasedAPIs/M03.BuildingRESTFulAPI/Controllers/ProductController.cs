using System.Text;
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

    [HttpDelete("{productId:guid}")]
    public IActionResult Delete(Guid productId)
    {

        if (!_repository.ExistsById(productId))
            return NotFound($"Product with Id '{productId}' not found");

        var succeeded = _repository.DeleteProduct(productId);

        if (!succeeded)
            return StatusCode(500, "Failed to update product");

        return NoContent();
    }

    [HttpPost("process")]
    public IActionResult ProcessAsync()
    {
        var jobId = Guid.NewGuid();
        return Accepted($"/api/products/status/{jobId}", new { jobId, status = "Processing" });
    }

    [HttpGet("status/{jobId}")]
    public IActionResult GetProcessingStatus(Guid jobId)
    {
        var isStillProcessing = false; // fake it

        return Ok(new { jobId, status = isStillProcessing ? "Processing" : "Completed" });

    }

    [HttpGet("csv")]
    public IActionResult GetProductsCSV()
    {
        var products = repository.GetProductsPage(1, 100);

        var csvBuilder = new StringBuilder();
        csvBuilder.AppendLine("Id,Name,Price");

        foreach (var p in products)
        {
            csvBuilder.AppendLine($"{p.Id},{p.Name},{p.Price}");
        }

        var fileBytes = Encoding.UTF8.GetBytes(csvBuilder.ToString());

        return File(fileBytes, "text/csv", "product-catalog_1_100.csv");
    }

    [HttpGet("physical-csv-file")]
    public IActionResult GetPhysicalFile()
    {
        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "Files", "Product.csv");

        return PhysicalFile(filePath, "text/csv", "products-export.csv");
    }

    [HttpGet("products-legacy")]
    public IActionResult GetRedirect()
    {
        return Redirect("/api/products/temp-products");
    }

    [HttpGet("temp-products")]
    public IActionResult TempProducts()
    {
        return Ok(new { message = "You're in the temp endpoint. Chill." });
    }

    [HttpGet("legacy-products")]
    public IActionResult GetPermanentRedirect()
    {
        return RedirectPermanent("/api/products/product-catalog");
    }

    [HttpGet("product-catalog")]
    public IActionResult Catalog()
    {
        return Ok(new { message = "This is the permanent new location." });
    }
}