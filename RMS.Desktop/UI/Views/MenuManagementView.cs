using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RMS.Common;
using RMS.Services;
using RMS.UI.Dialogs;
using RMS.UI.Navigation;
using MenuItem = RMS.Models.MenuItem;

namespace RMS.UI.Views;

// Menu management screen: add, edit, and toggle food and drink availability
public partial class MenuManagementView : BaseView, INavigationAware
{
    private readonly MenuService _menuService = new();
    private List<MenuItem> _menuItems = new();

    public MenuManagementView() : base()
    {
        InitializeComponent();

        if (!DesignMode)
        {
            cboAvailabilityFilter.SelectedIndex = 0;
        }
    }

    // Reload categories and items on navigation
    public override void OnNavigatedTo(object? parameter = null)
    {
        base.OnNavigatedTo(parameter);
        if (DesignMode) return;

        _ = LoadMenuItemsAsync();
    }

    // Fetch all menu items from the API
    private async Task LoadMenuItemsAsync()
    {
        try
        {
            _menuItems = await _menuService.GetAllMenuItemsAsync();
            PopulateCategoryFilter();
            RefreshGrid();
        }
        catch (Exception)
        {
            MessageBox.Show("Unable to load menu items. Please check the API connection.",
                "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Populate category dropdown from unique menu categories
    private void PopulateCategoryFilter()
    {
        string? current = cboCategoryFilter.SelectedItem?.ToString();
        cboCategoryFilter.Items.Clear();
        cboCategoryFilter.Items.Add("All Categories");

        var categories = _menuItems
            .Select(m => m.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .OrderBy(c => c);

        foreach (var category in categories) cboCategoryFilter.Items.Add(category);

        cboCategoryFilter.SelectedIndex = (current != null && cboCategoryFilter.Items.Contains(current))
            ? cboCategoryFilter.Items.IndexOf(current)
            : 0;
    }

    // Populate DataGridView with filtered menu items
    public void RefreshGrid()
    {
        if (DesignMode || Disposing || IsDisposed || dgvMenuItems.IsDisposed) return;

        string query = txtSearch.Text.Trim();
        string category = cboCategoryFilter.SelectedItem?.ToString() ?? "All Categories";
        int availIndex = cboAvailabilityFilter.SelectedIndex;

        var items = _menuItems.Where(m =>
            (string.IsNullOrEmpty(query) ||
             m.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             m.Category.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             m.Id.ToString().Contains(query)) &&
            (category == "All Categories" || string.Equals(m.Category, category, StringComparison.OrdinalIgnoreCase)) &&
            (availIndex == 0 || (availIndex == 1 ? m.IsAvailable : !m.IsAvailable))
        ).OrderBy(m => m.Id);

        dgvMenuItems.Rows.Clear();
        foreach (var item in items)
        {
            int row = dgvMenuItems.Rows.Add(
                item.Id.ToString(),
                item.Name,
                item.Category,
                $"{item.Price:N0} ETB",
                item.IsAvailable ? "Available" : "Unavailable");
            dgvMenuItems.Rows[row].Tag = item;
        }

        UpdateActionButtons();
    }

    // Helper to get currently selected menu item
    private MenuItem? GetSelectedMenuItem() => dgvMenuItems.CurrentRow?.Tag as MenuItem;

    // Enable/disable buttons based on item selection
    private void UpdateActionButtons()
    {
        bool hasSelection = GetSelectedMenuItem() != null;
        btnEditItem.Enabled = btnToggleStatus.Enabled = hasSelection;
    }

    // Grid selection change event
    private void dgvMenuItems_SelectionChanged(object sender, EventArgs e)
    {
        UpdateActionButtons();
    }

    // Double click row to edit item
    private void dgvMenuItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) _ = EditSelectedItemAsync();
    }

    // Open dialog to add new menu item
    private async void btnAddItem_Click(object sender, EventArgs e)
    {
        using var dialog = new MenuItemDialog();
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK && dialog.ResultItem != null)
        {
            try
            {
                await _menuService.CreateMenuItemAsync(dialog.ResultItem);
                await LoadMenuItemsAsync();
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to add menu item. Please check the API connection.",
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Edit item button click
    private void btnEditItem_Click(object sender, EventArgs e)
    {
        _ = EditSelectedItemAsync();
    }

    // Open dialog to edit selected menu item
    private async Task EditSelectedItemAsync()
    {
        var item = GetSelectedMenuItem();
        if (item == null) return;

        using var dialog = new MenuItemDialog(item);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK && dialog.ResultItem != null)
        {
            try
            {
                await _menuService.UpdateMenuItemAsync(dialog.ResultItem);
                await LoadMenuItemsAsync();
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to update menu item. Please check the API connection.",
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Toggle availability status of selected item
    private async void btnToggleStatus_Click(object sender, EventArgs e)
    {
        var item = GetSelectedMenuItem();
        if (item == null) return;

        try
        {
            var updated = new MenuItem(item.Id, item.Name, item.Category, item.Price, !item.IsAvailable);
            await _menuService.UpdateMenuItemAsync(updated);
            await LoadMenuItemsAsync();
        }
        catch (Exception)
        {
            MessageBox.Show("Unable to update availability. Please check the API connection.",
                "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Live search text change event
    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        RefreshGrid();
    }

    // Category or availability filter changed
    private void Filter_Changed(object sender, EventArgs e)
    {
        RefreshGrid();
    }

    // Reset search box and filters
    private void btnClearSearch_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        cboCategoryFilter.SelectedIndex = 0;
        cboAvailabilityFilter.SelectedIndex = 0;
        txtSearch.Focus();
        RefreshGrid();
    }
}
