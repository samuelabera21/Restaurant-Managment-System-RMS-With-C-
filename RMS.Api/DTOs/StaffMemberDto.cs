
namespace RMS.Api.DTOs;

public class StaffMemberDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Shift { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
