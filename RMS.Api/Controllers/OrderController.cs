
using Microsoft.AspNetCore.Mvc;
using RMS.Api.DTOs;
using RMS.Api.Services;

namespace RMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrderController(OrderService orderService)
    {
        _orderService = orderService;
    }

    // GET: api/order
    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetAll()
    {
        var orders = await _orderService.GetAllAsync();
        return Ok(orders);
    }

    // GET: api/order/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order == null)
            return NotFound();

        return Ok(order);
    }

    // POST: api/order
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderDto dto)
    {
        var order = await _orderService.CreateAsync(dto);

        if (order == null)
        {
            return BadRequest(
                "The assigned staff member must be active, and all menu items must exist and be available.");
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = order.Id },
            order);
    }

    // PUT: api/order/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateOrderDto dto)
    {
        var updated = await _orderService.UpdateAsync(id, dto);

        if (!updated)
            return BadRequest("Order cannot be edited or menu items are invalid.");

        return NoContent();
    }

    // PATCH: api/order/1/status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateOrderStatusDto dto)
    {
        var updated = await _orderService.UpdateStatusAsync(id, dto);

        if (!updated)
            return BadRequest("Order not found or status is invalid.");

        return NoContent();
    }
}
