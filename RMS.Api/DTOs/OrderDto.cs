
namespace RMS.Api.DTOs;

public class OrderDto
{
    public int Id { get; set; }

    public int OrderNumber { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public int TableNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = string.Empty;

    public int StaffMemberId { get; set; }

    public string StaffMemberName { get; set; } = string.Empty;

    public List<OrderItemDto> Items { get; set; } = new();

    public decimal Total => Items.Sum(item => item.Subtotal);
}
