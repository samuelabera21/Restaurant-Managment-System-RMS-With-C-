using RMS.Models;

namespace RMS.Services;

public class StaffService
{
    public async Task<List<StaffMember>> GetAllStaffAsync()
    {
        var staff = await ApiClient.GetAsync<List<StaffMember>>("api/Staff");
        return staff ?? new List<StaffMember>();
    }

    public async Task<StaffMember?> GetStaffByIdAsync(int staffId)
    {
        return await ApiClient.GetAsync<StaffMember>($"api/Staff/{staffId}");
    }

    public async Task<StaffMember?> CreateStaffAsync(StaffMember staff)
    {
        var payload = new
        {
            staff.FullName,
            staff.Role,
            staff.Shift,
            staff.IsActive
        };

        return await ApiClient.PostAsync<object, StaffMember>("api/Staff", payload);
    }

    public async Task UpdateStaffAsync(StaffMember staff)
    {
        var payload = new
        {
            staff.FullName,
            staff.Role,
            staff.Shift,
            staff.IsActive
        };

        await ApiClient.PutAsync($"api/Staff/{staff.Id}", payload);
    }
}
