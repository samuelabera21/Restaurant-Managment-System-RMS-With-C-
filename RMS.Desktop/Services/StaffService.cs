
using RMS.Models;

namespace RMS.Services;

public class StaffService
{
    public async Task<StaffMember?> GetStaffByIdAsync(int staffId)
    {
        return await ApiClient.GetAsync<StaffMember>($"api/Staff/{staffId}");
    }
}
