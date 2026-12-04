
using Microsoft.AspNetCore.Mvc;
using RMS.Api.DTOs;
using RMS.Api.Services;

namespace RMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly MenuService _menuService;

    public MenuController(MenuService menuService)
    {
        _menuService = menuService;
    }

    // GET: api/menu
    [HttpGet]
    public async Task<ActionResult<List<MenuItemDto>>> GetAll()
    {
        var items = await _menuService.GetAllAsync();
        return Ok(items);
    }

    // GET: api/menu/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MenuItemDto>> GetById(int id)
    {
        var item = await _menuService.GetByIdAsync(id);

        if (item == null)
            return NotFound();

        return Ok(item);
    }

    // POST: api/menu
    [HttpPost]
    public async Task<ActionResult<MenuItemDto>> Create(
        CreateMenuItemDto dto)
    {
        var item = await _menuService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = item.Id },
            item);
    }

    // PUT: api/menu/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateMenuItemDto dto)
    {
        var updated = await _menuService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/menu/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _menuService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
