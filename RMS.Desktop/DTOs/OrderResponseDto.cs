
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
}
