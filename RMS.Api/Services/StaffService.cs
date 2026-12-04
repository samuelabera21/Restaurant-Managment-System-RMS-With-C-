
using Microsoft.EntityFrameworkCore;
using RMS.Api.DTOs;
using RMS.Data;
using RMS.Data.Entities;

namespace RMS.Api.Services;

public class StaffService
{
    private readonly AppDbContext _context;

    public StaffService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StaffMemberDto>> GetAllAsync()
    {
        return await _context.StaffMembers
            .Select(staff => new StaffMemberDto
            {
                Id = staff.Id,
                FullName = staff.FullName,
                Role = staff.Role,
                Shift = staff.Shift,
                IsActive = staff.IsActive
            })
            .ToListAsync();
    }

    public async Task<StaffMemberDto?> GetByIdAsync(int id)
    {
        var staff = await _context.StaffMembers.FindAsync(id);

        if (staff == null)
            return null;

        return new StaffMemberDto
        {
            Id = staff.Id,
            FullName = staff.FullName,
            Role = staff.Role,
            Shift = staff.Shift,
            IsActive = staff.IsActive
        };
    }

    public async Task<StaffMemberDto> CreateAsync(CreateStaffMemberDto dto)
    {
        var staff = new StaffMember
        {
            FullName = dto.FullName,
            Role = dto.Role,
            Shift = dto.Shift,
            IsActive = dto.IsActive
        };

        _context.StaffMembers.Add(staff);
        await _context.SaveChangesAsync();

        return new StaffMemberDto
        {
            Id = staff.Id,
            FullName = staff.FullName,
            Role = staff.Role,
            Shift = staff.Shift,
            IsActive = staff.IsActive
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateStaffMemberDto dto)
    {
        var staff = await _context.StaffMembers.FindAsync(id);

        if (staff == null)
            return false;

        staff.FullName = dto.FullName;
        staff.Role = dto.Role;
        staff.Shift = dto.Shift;
        staff.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var staff = await _context.StaffMembers.FindAsync(id);

        if (staff == null)
            return false;

        // Deactivate instead of deleting staff linked to historical orders.
        staff.IsActive = false;

        await _context.SaveChangesAsync();

        return true;
    }
}
