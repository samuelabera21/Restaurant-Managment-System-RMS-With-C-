
using RMS.Models;

namespace RMS.DTOs;

public class OrderResponseDto
{
    public int Id { get; set; }

    public int OrderNumber { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int TableNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = string.Empty;

    public int StaffMemberId { get; set; }

    public string StaffMemberName { get; set; } = string.Empty;

    public List<OrderItemResponseDto> Items { get; set; } = new();

    public decimal Total => Items.Sum(item => item.Subtotal);

    // Map API DTO to Desktop Order model
    public Order ToOrder()
    {
        var parsedStatus = Enum.TryParse<OrderStatus>(Status, true, out var status)
            ? status
            : OrderStatus.Pending;

        var order = new Order(OrderNumber, CustomerName, TableNumber, parsedStatus, CreatedAt)
        {
            Id = Id,
            WaiterName = string.IsNullOrWhiteSpace(StaffMemberName) ? "Staff" : StaffMemberName
        };

        foreach (var item in Items)
        {
            order.Items.Add(new OrderItem(item.MenuItemId, item.ItemName, item.UnitPrice, item.Quantity));
        }

        return order;
    }
}
