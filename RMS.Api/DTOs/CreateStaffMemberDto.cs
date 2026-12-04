
using System.ComponentModel.DataAnnotations;

namespace RMS.Api.DTOs;

public class CreateStaffMemberDto
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Role { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Shift { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
