
namespace RMS.Data.Entities;

public class StaffMember
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Role { get; set; } = "Waiter";

    public string Shift { get; set; } = "Day Shift";

    public bool IsActive { get; set; } = true;
}
