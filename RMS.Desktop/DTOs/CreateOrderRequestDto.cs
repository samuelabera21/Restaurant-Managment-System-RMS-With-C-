
namespace RMS.DTOs;

public class CreateOrderRequestDto
{
    public string CustomerName { get; set; } = string.Empty;

    public int TableNumber { get; set; }

    public int StaffMemberId { get; set; }

    public List<CreateOrderItemRequestDto> Items { get; set; } = new();
}
