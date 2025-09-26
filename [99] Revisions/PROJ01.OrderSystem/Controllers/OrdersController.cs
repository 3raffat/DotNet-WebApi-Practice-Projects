using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PROJ01.OrderSystem.Dtos.Requests;
using PROJ01.OrderSystem.Dtos.Responses;
using PROJ01.OrderSystem.Models;
using PROJ01.OrderSystem.Repositories.Abstraction;

namespace PROJ01.OrderSystem.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderRepository _repository, IMapper _mapper) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetOrders(CancellationToken cancellation = default)
    {
        var products = await _repository.GetListAsync(cancellation);
        if (!products.Any())
            return NotFound();

        var response = _mapper.Map<List<OrderResponse>>(products);

        return Ok(response);
    }

    [HttpGet("{orderId:guid}")]
    public async Task<IActionResult> GetOrderById([FromRoute] Guid orderId, CancellationToken cancellation = default)
    {
        var order = await _repository.GetByIdAsync(orderId);

        if (order is null)
            return NotFound();

        var response = _mapper.Map<OrderResponse>(order);

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellation = default)
    {
        if (request is null)
            return BadRequest();

        var order = _mapper.Map<Order>(request);

        await _repository.AddAsync(order, cancellation);

        return Created();
    }

    [HttpDelete("{orderId:guid}")]
    public async Task<IActionResult> DeleteOrder([FromRoute] Guid orderId, CancellationToken cancellation = default)
    {
        if (orderId == Guid.Empty)
            return BadRequest("Invalid Product Id.");

        if (!await _repository.ExistsByIdAsync(orderId, cancellation))

            return NotFound($"Order with Id {orderId} is not found");

        await _repository.DeleteAsync(orderId, cancellation);

        return NoContent();

    }

    [HttpPut("{orderId:guid}")]
    public async Task<IActionResult> UpdateOrder([FromRoute] Guid orderId, UpdateOrderRequest request, CancellationToken cancellation = default)
    {
        if (orderId == Guid.Empty)
            return BadRequest("Invalid Product Id.");

        var order = await _repository.GetByIdAsync(orderId, cancellation);

        if (order is null)
            return NotFound($"Order with Id {orderId} is not found");

        _mapper.Map(request, order);

        order.Items.Clear();


        await _repository.UpdateAsync(order);

        return Ok();
    }

}