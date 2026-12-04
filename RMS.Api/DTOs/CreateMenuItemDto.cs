
using System.ComponentModel.DataAnnotations;

namespace RMS.Api.DTOs;

public class CreateMenuItemDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;
}
