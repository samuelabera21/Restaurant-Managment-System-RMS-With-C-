
using System.ComponentModel.DataAnnotations;

namespace RMS.Api.DTOs;

public class CreateOrderDto
{
    [Required]
    [StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [Range(1, 1000)]
    public int TableNumber { get; set; }

    [Range(1, int.MaxValue)]
    public int StaffMemberId { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}
