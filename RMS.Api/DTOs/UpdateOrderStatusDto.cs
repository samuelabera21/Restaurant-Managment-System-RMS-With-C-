
using System.ComponentModel.DataAnnotations;

namespace RMS.Api.DTOs;

public class UpdateOrderStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
