
using Microsoft.EntityFrameworkCore;
using RMS.Api.DTOs;
using RMS.Data;
using RMS.Data.Entities;

namespace RMS.Api.Services;

public class MenuService
{
    private readonly AppDbContext _context;

    public MenuService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<MenuItemDto>> GetAllAsync()
    {
        return await _context.MenuItems
            .Select(item => new MenuItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Category = item.Category,
                Price = item.Price,
                IsAvailable = item.IsAvailable
            })
            .ToListAsync();
    }

    public async Task<MenuItemDto?> GetByIdAsync(int id)
    {
        var item = await _context.MenuItems.FindAsync(id);

        if (item == null)
            return null;

        return new MenuItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Category = item.Category,
            Price = item.Price,
            IsAvailable = item.IsAvailable
        };
    }

    public async Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto)
    {
        var item = new MenuItem
        {
            Name = dto.Name,
            Category = dto.Category,
            Price = dto.Price,
            IsAvailable = dto.IsAvailable
        };

        _context.MenuItems.Add(item);
        await _context.SaveChangesAsync();

        return new MenuItemDto
        {
            Id = item.Id,
            Name = item.Name,
            Category = item.Category,
            Price = item.Price,
            IsAvailable = item.IsAvailable
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateMenuItemDto dto)
    {
        var item = await _context.MenuItems.FindAsync(id);

        if (item == null)
            return false;

        item.Name = dto.Name;
        item.Category = dto.Category;
        item.Price = dto.Price;
        item.IsAvailable = dto.IsAvailable;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _context.MenuItems.FindAsync(id);

        if (item == null)
            return false;

        // Deactivate instead of deleting historical menu records.
        item.IsAvailable = false;

        await _context.SaveChangesAsync();

        return true;
    }
}
