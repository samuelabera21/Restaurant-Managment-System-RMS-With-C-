using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RMS.Common;
using RMS.Models;
using RMS.Services;
using RMS.UI.Dialogs;
using RMS.UI.Navigation;

namespace RMS.UI.Views;

// Staff management screen: manage waiters, shifts, and active status
public partial class StaffManagementView : BaseView, INavigationAware
{
    private readonly StaffService _staffService = new();
    private List<StaffMember> _staffMembers = new();

    public StaffManagementView() : base()
    {
        InitializeComponent();
    }

    // Reload grid when navigating to this view
    public override void OnNavigatedTo(object? parameter = null)
    {
        base.OnNavigatedTo(parameter);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        _ = LoadStaffAsync();
    }

    // Fetch all staff members from the API
    private async Task LoadStaffAsync()
    {
        try
        {
            _staffMembers = await _staffService.GetAllStaffAsync();
            RefreshStaffGrid();
        }
        catch (Exception)
        {
            MessageBox.Show("Unable to load staff list. Please check the API connection.",
                "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Populate DataGridView with filtered staff members
    public void RefreshStaffGrid()
    {
        if (DesignMode || Disposing || IsDisposed || dgvStaff.IsDisposed) return;

        string query = txtSearch.Text.Trim();
        var staffList = _staffMembers
            .Where(s => string.IsNullOrEmpty(query) ||
                        s.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        s.Id.ToString().Contains(query) ||
                        s.Shift.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.Id);

        dgvStaff.Rows.Clear();
        foreach (var staff in staffList)
        {
            int row = dgvStaff.Rows.Add(
                staff.Id.ToString(),
                staff.FullName,
                staff.Role,
                staff.Shift,
                staff.IsActive ? "Active" : "Inactive");
            dgvStaff.Rows[row].Tag = staff;
        }

        UpdateActionButtons();
    }

    // Helper to get currently selected staff member
    private StaffMember? GetSelectedStaff() => dgvStaff.CurrentRow?.Tag as StaffMember;

    // Enable or disable edit buttons (Manager record is protected)
    private void UpdateActionButtons()
    {
        var staff = GetSelectedStaff();
        bool isEditable = staff != null && staff.Role != "Manager";
        btnEditStaff.Enabled = btnToggleStatus.Enabled = isEditable;
    }

    // Grid selection change event
    private void dgvStaff_SelectionChanged(object sender, EventArgs e)
    {
        UpdateActionButtons();
    }

    // Double click row to edit
    private void dgvStaff_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) _ = EditSelectedStaffAsync();
    }

    // Open dialog to register new waiter
    private async void btnAddStaff_Click(object sender, EventArgs e)
    {
        using var dialog = new StaffMemberDialog();
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK && dialog.ResultStaff != null)
        {
            try
            {
                await _staffService.CreateStaffAsync(dialog.ResultStaff);
                await LoadStaffAsync();
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to add waiter. Please check the API connection.",
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Edit staff button click
    private void btnEditStaff_Click(object sender, EventArgs e)
    {
        _ = EditSelectedStaffAsync();
    }

    // Open dialog to edit selected waiter
    private async Task EditSelectedStaffAsync()
    {
        var staff = GetSelectedStaff();
        if (staff == null || staff.Role == "Manager") return;

        using var dialog = new StaffMemberDialog(staff);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK && dialog.ResultStaff != null)
        {
            try
            {
                await _staffService.UpdateStaffAsync(dialog.ResultStaff);
                await LoadStaffAsync();
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to update waiter. Please check the API connection.",
                    "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // Toggle active status for selected waiter
    private async void btnToggleStatus_Click(object sender, EventArgs e)
    {
        var staff = GetSelectedStaff();
        if (staff == null || staff.Role == "Manager") return;

        try
        {
            var updated = new StaffMember(staff.Id, staff.FullName, staff.Role, staff.Shift, !staff.IsActive);
            await _staffService.UpdateStaffAsync(updated);
            await LoadStaffAsync();
        }
        catch (Exception)
        {
            MessageBox.Show("Unable to update waiter status. Please check the API connection.",
                "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Live search input change
    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        RefreshStaffGrid();
    }

    // Reset search box
    private void btnClearSearch_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        txtSearch.Focus();
        RefreshStaffGrid();
    }
}
