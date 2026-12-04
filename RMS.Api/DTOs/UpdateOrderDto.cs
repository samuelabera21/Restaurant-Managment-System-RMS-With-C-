using System.ComponentModel.DataAnnotations;

namespace RMS.Api.DTOs;

public class UpdateOrderDto
{
    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Range(1, 1000)]
    public int TableNumber { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}
