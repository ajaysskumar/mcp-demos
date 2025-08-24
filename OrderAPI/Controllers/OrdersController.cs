using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderAPI.Data;
using OrderAPI.Models;

namespace OrderAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrdersDbContext _db;

    public OrdersController(OrdersDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _db.Orders.OrderByDescending(o => o.OrderDate).ToListAsync();
        return Ok(orders);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderCreateDto dto)
    {
        if (dto == null) return BadRequest();
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = dto.CustomerName,
            PhoneNumber = dto.PhoneNumber,
            OrderDate = DateTime.UtcNow,
            TotalAmount = dto.TotalAmount
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] OrderUpdateDto dto)
    {
        if (dto == null || id != dto.Id) return BadRequest();
        var existing = await _db.Orders.FindAsync(id);
        if (existing == null) return NotFound();
        existing.CustomerName = dto.CustomerName;
        existing.PhoneNumber = dto.PhoneNumber;
        existing.OrderDate = dto.OrderDate;
        existing.TotalAmount = dto.TotalAmount;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _db.Orders.FindAsync(id);
        if (existing == null) return NotFound();
        _db.Orders.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
