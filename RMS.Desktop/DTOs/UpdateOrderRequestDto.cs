namespace RMS.DTOs;

public class UpdateOrderRequestDto
{
    public string CustomerName { get; set; } = string.Empty;

    public int TableNumber { get; set; }

    public List<CreateOrderItemRequestDto> Items { get; set; } = new();
}
