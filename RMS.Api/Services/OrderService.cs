
using Microsoft.EntityFrameworkCore;
using RMS.Api.DTOs;
using RMS.Data;
using RMS.Data.Entities;

namespace RMS.Api.Services;

public class OrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderDto>> GetAllAsync()
    {
        var orders = await _context.Orders
            .Include(o => o.StaffMember)
            .Include(o => o.Items)
            .ToListAsync();

        return orders.Select(MapToDto).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _context.Orders
            .Include(o => o.StaffMember)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        return order == null ? null : MapToDto(order);
    }

    public async Task<OrderDto?> CreateAsync(CreateOrderDto dto)
    {
        // Verify that the assigned staff member exists and is active.
        var staff = await _context.StaffMembers
            .FirstOrDefaultAsync(s =>
                s.Id == dto.StaffMemberId && s.IsActive);

        if (staff == null)
            return null;

        // Retrieve the requested available menu items.
        var menuItemIds = dto.Items
            .Select(i => i.MenuItemId)
            .Distinct()
            .ToList();

        var menuItems = await _context.MenuItems
            .Where(m => menuItemIds.Contains(m.Id) && m.IsAvailable)
            .ToListAsync();

        if (menuItems.Count != menuItemIds.Count)
            return null;

        // Generate the next order number.
        var lastOrderNumber = await _context.Orders
            .MaxAsync(o => (int?)o.OrderNumber) ?? 0;

        var order = new Order
        {
            OrderNumber = lastOrderNumber + 1,
            CustomerName = dto.CustomerName,
            TableNumber = dto.TableNumber,
            StaffMemberId = dto.StaffMemberId,
            Status = OrderStatus.Pending
        };

        // Save item names and prices as historical snapshots.
        foreach (var requestedItem in dto.Items)
        {
            var menuItem = menuItems.First(m =>
                m.Id == requestedItem.MenuItemId);

            order.Items.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                ItemName = menuItem.Name,
                UnitPrice = menuItem.Price,
                Quantity = requestedItem.Quantity
            });
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(order.Id);
    }

    public async Task<bool> UpdateStatusAsync(
        int id,
        UpdateOrderStatusDto dto)
    {
        if (!Enum.TryParse<OrderStatus>(
                dto.Status, true, out var newStatus) ||
            !Enum.IsDefined(typeof(OrderStatus), newStatus))
        {
            return false;
        }

        var order = await _context.Orders.FindAsync(id);

        if (order == null)
            return false;

        order.Status = newStatus;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateAsync(int id, UpdateOrderDto dto)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null ||
            order.Status == OrderStatus.Completed ||
            order.Status == OrderStatus.Cancelled)
        {
            return false;
        }

        var existingMenuItemIds = order.Items
            .Select(i => i.MenuItemId)
            .ToHashSet();

        var menuItemIds = dto.Items
            .Select(i => i.MenuItemId)
            .Distinct()
            .ToList();

        var menuItems = await _context.MenuItems
            .Where(m => menuItemIds.Contains(m.Id) &&
                        (m.IsAvailable || existingMenuItemIds.Contains(m.Id)))
            .ToListAsync();

        if (menuItems.Count != menuItemIds.Count)
            return false;

        order.CustomerName = dto.CustomerName.Trim();
        order.TableNumber = dto.TableNumber;

        _context.OrderItems.RemoveRange(order.Items);
        order.Items.Clear();

        foreach (var requestedItem in dto.Items)
        {
            var menuItem = menuItems.First(m => m.Id == requestedItem.MenuItemId);
            order.Items.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                ItemName = menuItem.Name,
                UnitPrice = menuItem.Price,
                Quantity = requestedItem.Quantity
            });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerName = order.CustomerName,
            TableNumber = order.TableNumber,
            CreatedAt = order.CreatedAt,
            Status = order.Status.ToString(),
            StaffMemberId = order.StaffMemberId,
            StaffMemberName = order.StaffMember?.FullName ?? string.Empty,

            Items = order.Items.Select(item => new OrderItemDto
            {
                Id = item.Id,
                MenuItemId = item.MenuItemId,
                ItemName = item.ItemName,
                UnitPrice = item.UnitPrice,
                Quantity = item.Quantity
            }).ToList()
        };
    }
}
