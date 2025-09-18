using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PROJ01.OrderSystem.Dtos.Requests;
using PROJ01.OrderSystem.Dtos.Responses;
using PROJ01.OrderSystem.Models;
using PROJ01.OrderSystem.Repositories.Abstraction;

namespace PROJ01.OrderSystem.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IRepository<Product> _repository, IMapper _mapper) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetProducts(CancellationToken cancellation = default)
    {
        var data = await _repository.GetListAsync(cancellation);
        if (!data.Any())
            return NotFound();

        var response = _mapper.Map<List<ProductResponse>>(data);

        return Ok(response);
    }

    [HttpGet("{productId:guid}")]
    public async Task<IActionResult> GetProductById([FromRoute] Guid productId, CancellationToken cancellation)
    {
        var data = await _repository.GetByIdAsync(productId, cancellation);

        var response = _mapper.Map<ProductResponse>(data);

        return data is null ? NotFound() : Ok(response);

    }

    [HttpPost]
    public async Task<IActionResult> AddProduct([FromBody] CreateProductRequest request, CancellationToken cancellation)
    {
        if (await _repository.ExistsByNameAsync(request.Name, cancellation))
            return Conflict($"Product with name {request.Name} is Exists");

        var prduct = _mapper.Map<Product>(request);

        await _repository.AddAsync(prduct);

        return Created();
    }
    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> DeleteProduct([FromRoute] Guid productId, CancellationToken cancellation)
    {
        if (productId == Guid.Empty)
            return BadRequest("Invalid Product Id.");

        if (!await _repository.ExistsByIdAsync(productId, cancellation))

            return NotFound($"Product with Id {productId} is not found");

        await _repository.DeleteAsync(productId, cancellation);

        return NoContent();
    }

    [HttpPut("{productId:guid}")]
    public async Task<IActionResult> UpdateProduct([FromRoute] Guid productId, [FromBody] UpdateProductRequest request, CancellationToken cancellation)
    {
        if (productId == Guid.Empty)
            return BadRequest("Invalid Product Id.");

        var product = await _repository.GetByIdAsync(productId, cancellation);

        if (product is null)
            return NotFound($"Product with Id {productId} is not found");

        if (await _repository.ExistsByNameAsync(request.Name, cancellation)
            && !string.Equals(product.Name, request.Name, StringComparison.OrdinalIgnoreCase))
        {
            return Conflict($"Another product with name '{request.Name}' already exists.");
        }

        _mapper.Map(request, product);

        await _repository.UpdateAsync(product, cancellation);

        return Ok(product);
    }

}