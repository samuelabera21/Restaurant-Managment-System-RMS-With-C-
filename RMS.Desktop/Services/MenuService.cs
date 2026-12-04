
using RMS.Models;
using MenuModel = RMS.Models.MenuItem;

namespace RMS.Services;

public class MenuService
{
    public async Task<List<MenuModel>> GetAvailableMenuItemsAsync()
    {
        var menuItems = await ApiClient.GetAsync<List<MenuModel>>("api/Menu");

        return menuItems?
            .Where(item => item.IsAvailable)
            .ToList() ?? new List<MenuModel>();
    }
}
