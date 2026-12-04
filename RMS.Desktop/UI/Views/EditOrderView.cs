using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RMS.Common;
using RMS.DTOs;
using RMS.Models;
using RMS.Services;
using RMS.UI.Dialogs;
using RMS.UI.Navigation;
using MenuItem = RMS.Models.MenuItem;

namespace RMS.UI.Views;

// Edit order screen: modify active order customer, table, and items
public partial class EditOrderView : BaseView, INavigationAware
{
    private readonly OrderApiService _orderApiService = new();
    private readonly MenuService _menuService = new();

    private Order? _originalOrder;
    private readonly List<OrderItem> _editItems = new();
    private bool _hasUnsavedChanges = false;
    private bool _isOrderCompleted = false;

    public EditOrderView() : base()
    {
        InitializeComponent();
    }

    // Load order data when navigated to this view
    public override void OnNavigatedTo(object? parameter = null)
    {
        base.OnNavigatedTo(parameter);
        if (DesignMode) return;

        if (parameter is int orderId && orderId > 0)
        {
            _ = LoadOrderDataAsync(orderId);
        }
    }

    // Fetch available menu items and target order from API
    private async Task LoadOrderDataAsync(int orderId)
    {
        try
        {
            var available = await _menuService.GetAvailableMenuItemsAsync();
            cboMenuItems.Items.Clear();
            foreach (var item in available) cboMenuItems.Items.Add(item);
            if (cboMenuItems.Items.Count > 0) cboMenuItems.SelectedIndex = 0;

            _originalOrder = await _orderApiService.GetOrderByIdAsync(orderId);
            LoadOrderForEditing(_originalOrder);
        }
        catch (Exception)
        {
            MessageBox.Show("Unable to load order for editing. Please check the API connection.",
                "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Populate form with existing order data
    private void LoadOrderForEditing(Order? order)
    {
        if (order == null || IsDisposed || Disposing) return;

        _hasUnsavedChanges = false;
        _isOrderCompleted = order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled;

        lblOrderNumberBadge.Text = order.CanEdit ? order.OrderNumber.ToString() : $"{order.OrderNumber} (Locked)";
        txtCustomerName.Text = order.CustomerName;
        numTableNumber.Value = Math.Clamp(order.TableNumber, (int)numTableNumber.Minimum, (int)numTableNumber.Maximum);
        lblSubheaderContext.Text = $"Order {order.OrderNumber} - {order.CustomerName} • Table {order.TableNumber} • {(order.CanEdit ? "Existing order" : "Read-only order")}";

        UpdateStatusBadge(order.Status);

        // Copy existing items into edit buffer
        _editItems.Clear();
        foreach (var item in order.Items)
            _editItems.Add(new OrderItem(item.MenuItemId, item.ItemName, item.UnitPrice, item.Quantity));

        RefreshItemsTable();

        // Lock controls if order is completed or cancelled
        txtCustomerName.ReadOnly = _isOrderCompleted;
        numTableNumber.Enabled = cboMenuItems.Enabled = numQuantity.Enabled = btnAddItem.Enabled = !_isOrderCompleted;
        btnSaveChanges.Enabled = btnCancelChanges.Enabled = !_isOrderCompleted;
        btnBackToDetails.Visible = _isOrderCompleted;
    }

    // Flag that unsaved edits exist
    private void MarkDirty()
    {
        if (_isOrderCompleted) return;
        _hasUnsavedChanges = true;
        if (_originalOrder != null)
        {
            lblSubheaderContext.Text = $"Order {_originalOrder.OrderNumber} - {txtCustomerName.Text.Trim()} • Table {numTableNumber.Value} • Unsaved changes";
        }
    }

    // Add selected item into the order edit buffer
    private void AddSelectedItem()
    {
        if (_isOrderCompleted) return;

        string custName = txtCustomerName.Text.Trim();
        if (string.IsNullOrWhiteSpace(custName))
        {
            txtCustomerName.BackColor = Color.FromArgb(254, 242, 242);
            txtCustomerName.Focus();
            return;
        }

        if (cboMenuItems.SelectedItem is not MenuItem selectedMenu) return;

        int qty = (int)numQuantity.Value;
        if (qty <= 0) return;

        var existing = _editItems.FirstOrDefault(i => i.MenuItemId == selectedMenu.Id);
        if (existing != null) existing.Quantity += qty;
        else _editItems.Add(OrderItem.CreateFromMenuItem(selectedMenu, qty));

        numQuantity.Value = 1;
        RefreshItemsTable();
        MarkDirty();
    }

    // Refresh table rows and order total
    private void RefreshItemsTable()
    {
        dgvItems.Rows.Clear();
        decimal total = 0m;

        foreach (var item in _editItems)
        {
            int row = dgvItems.Rows.Add(item.ItemName, $"{item.UnitPrice:N0} ETB", item.Quantity, $"{item.Subtotal:N0} ETB", "Remove");
            dgvItems.Rows[row].Tag = item;
            total += item.Subtotal;
        }

        lblTotalAmount.Text = $"Total: {total:N0} ETB";
    }

    // Remove item from edited order
    private void dgvItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && !_isOrderCompleted && e.ColumnIndex == colAction.Index && dgvItems.Rows[e.RowIndex].Tag is OrderItem item)
        {
            _editItems.Remove(item);
            RefreshItemsTable();
            MarkDirty();
        }
    }

    // Validate and save updated order details through the API
    private async Task SaveChangesAsync()
    {
        if (_originalOrder == null || _isOrderCompleted) return;

        string custName = txtCustomerName.Text.Trim();
        int tableNum = (int)numTableNumber.Value;

        lblCustomerNameError.Visible = string.IsNullOrWhiteSpace(custName);
        lblTableNumberError.Visible = tableNum <= 0;

        if (string.IsNullOrWhiteSpace(custName) || tableNum <= 0 || _editItems.Count == 0)
        {
            if (_editItems.Count == 0)
            {
                MessageBox.Show("Add at least one item before saving changes.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return;
        }

        btnSaveChanges.Enabled = false;

        try
        {
            var request = new UpdateOrderRequestDto
            {
                CustomerName = custName,
                TableNumber = tableNum,
                Items = _editItems.Select(item => new CreateOrderItemRequestDto
                {
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity
                }).ToList()
            };

            await _orderApiService.UpdateOrderAsync(_originalOrder.Id, request);
            _hasUnsavedChanges = false;
            lblSubheaderContext.Text = $"Order {_originalOrder.OrderNumber} - {custName} • Table {tableNum} • All changes saved";
            btnBackToDetails.Visible = true;
        }
        catch (Exception)
        {
            MessageBox.Show("Unable to save order changes. Please check the API connection.",
                "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnSaveChanges.Enabled = !_isOrderCompleted;
        }
    }

    // Revert changes or navigate back to details
    private void CancelChanges()
    {
        if (_hasUnsavedChanges && _originalOrder != null)
        {
            if (ConfirmationDialog.Confirm(this, "Edit Order", "Discard unsaved changes?",
                $"Your changes to Order {_originalOrder.OrderNumber} will be lost.", "Discard Changes"))
            {
                LoadOrderForEditing(_originalOrder);
            }
        }
        else if (_originalOrder != null)
        {
            Navigate(ViewType.OrderDetails, _originalOrder.Id);
        }
    }

    // Update status badge color and text
    private void UpdateStatusBadge(OrderStatus status)
    {
        lblCurrentStatusBadge.Text = status.ToString();
        lblCurrentStatusBadge.ForeColor = status switch
        {
            OrderStatus.Pending => AppTheme.StatusPendingText,
            OrderStatus.Preparing => AppTheme.StatusPreparingText,
            OrderStatus.Ready => AppTheme.StatusReadyText,
            OrderStatus.Completed => AppTheme.StatusCompletedText,
            _ => AppTheme.StatusCancelledText
        };
    }

    // Input changed handler
    private void Input_Changed(object sender, EventArgs e)
    {
        MarkDirty();
    }

    // Add item button click
    private void btnAddItem_Click(object sender, EventArgs e)
    {
        AddSelectedItem();
    }

    // Save changes button click
    private void btnSaveChanges_Click(object sender, EventArgs e)
    {
        _ = SaveChangesAsync();
    }

    // Cancel changes button click
    private void btnCancelChanges_Click(object sender, EventArgs e)
    {
        CancelChanges();
    }

    // Return to order details button click
    private void btnBackToDetails_Click(object sender, EventArgs e)
    {
        if (_originalOrder != null) Navigate(ViewType.OrderDetails, _originalOrder.Id);
    }
}
