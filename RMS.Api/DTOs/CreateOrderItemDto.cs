
using System.ComponentModel.DataAnnotations;

namespace RMS.Api.DTOs;

public class CreateOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int MenuItemId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }
}
