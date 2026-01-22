using Microsoft.AspNetCore.Mvc;
using OrdersAPI.DTOs;
using OrdersAPI.Filters;
using OrdersAPI.Services;

namespace OrdersAPI.Controllers;

[ApiController]
[Route("api/pedidos")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    [ServiceFilter(typeof(ValidationFilter<CreateOrderDto>))]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto createOrderDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var orderDto = await _orderService.CreateAsync(createOrderDto);

        return CreatedAtAction(nameof(GetOrderById), new { id = orderDto.Id }, orderDto);
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        var order = await _orderService.GetOrderById(id);

        if (order == null)
            return NotFound($"Pedido {id} não encontrado.");

        return Ok(order);
    }

    [HttpGet]
    public async Task<IActionResult> GetOrderByStatus(string status)
    {
        var orders = await _orderService.GetOrdersByStatusAsync(status);
       
        return Ok(orders);
    }

    [HttpGet]
    [Route("all")]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _orderService.GetAllOrdersAsync();

        return Ok(orders);
    }

    [HttpPut]
    [ServiceFilter(typeof(ValidationFilter<UpdateOrderDto>))]
    public async Task<IActionResult> Update([FromBody] UpdateOrderDto updateOrderDto)
    {
        var order = await _orderService.GetOrderById(updateOrderDto.Id);
        if (order == null)
            return NotFound($"Pedido {updateOrderDto.Id} não encontrado.");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

      var orderDto = await _orderService.UpdateAsync(updateOrderDto);
        return Ok(orderDto);
    }

    [HttpPut]
    [Route("{id}/cancelar")]
    public async Task<IActionResult> UpdateToCancel(Guid id)
    {
        var order = await _orderService.GetOrderById(id);
        if (order == null)
            return NotFound($"Pedido {id} não encontrado.");

        var (success, errorMessage) = await _orderService.CancelOrderAsync(id);

        if (!success)
            return BadRequest(new { error = errorMessage });

        return Ok(order);
    }

    [HttpDelete]
    [Route("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _orderService.DeleteAsync(id);
        return NoContent();
    }
}