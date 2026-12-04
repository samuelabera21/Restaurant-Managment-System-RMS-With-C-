using MenuModel = RMS.Models.MenuItem;

namespace RMS.Services;

public class MenuService
{
    public async Task<List<MenuModel>> GetAllMenuItemsAsync()
    {
        var menuItems = await ApiClient.GetAsync<List<MenuModel>>("api/Menu");
        return menuItems ?? new List<MenuModel>();
    }

    public async Task<List<MenuModel>> GetAvailableMenuItemsAsync()
    {
        var menuItems = await GetAllMenuItemsAsync();
        return menuItems.Where(item => item.IsAvailable).ToList();
    }

    public async Task<MenuModel?> CreateMenuItemAsync(MenuModel item)
    {
        var payload = new
        {
            item.Name,
            item.Category,
            item.Price,
            item.IsAvailable
        };

        return await ApiClient.PostAsync<object, MenuModel>("api/Menu", payload);
    }

    public async Task UpdateMenuItemAsync(MenuModel item)
    {
        var payload = new
        {
            item.Name,
            item.Category,
            item.Price,
            item.IsAvailable
        };

        await ApiClient.PutAsync($"api/Menu/{item.Id}", payload);
    }
}
