
using Microsoft.AspNetCore.Mvc;
using RMS.Api.DTOs;
using RMS.Api.Services;

namespace RMS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffController : ControllerBase
{
    private readonly StaffService _staffService;

    public StaffController(StaffService staffService)
    {
        _staffService = staffService;
    }

    // GET: api/staff
    [HttpGet]
    public async Task<ActionResult<List<StaffMemberDto>>> GetAll()
    {
        var staff = await _staffService.GetAllAsync();
        return Ok(staff);
    }

    // GET: api/staff/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<StaffMemberDto>> GetById(int id)
    {
        var staff = await _staffService.GetByIdAsync(id);

        if (staff == null)
            return NotFound();

        return Ok(staff);
    }

    // POST: api/staff
    [HttpPost]
    public async Task<ActionResult<StaffMemberDto>> Create(
        CreateStaffMemberDto dto)
    {
        var staff = await _staffService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = staff.Id },
            staff);
    }

    // PUT: api/staff/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateStaffMemberDto dto)
    {
        var updated = await _staffService.UpdateAsync(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/staff/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _staffService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
