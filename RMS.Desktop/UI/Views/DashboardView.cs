using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RMS.Common;
using RMS.Models;
using RMS.Services;
using RMS.UI.Navigation;

namespace RMS.UI.Views;

// Dashboard screen: overview KPIs and recent orders table
public partial class DashboardView : BaseView
{
    private readonly OrderApiService _orderApiService = new();

    public DashboardView()
    {
        InitializeComponent();

        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        dgvRecentOrders.CellDoubleClick += dgvRecentOrders_CellDoubleClick;
    }

    // Refresh KPIs and recent orders when navigated to this view
    public override void OnNavigatedTo(object? parameter = null)
    {
        base.OnNavigatedTo(parameter);
        btnNewOrder.Visible = ApiClient.CurrentUser?.Role != "Manager";
        _ = LoadDashboardAsync();
    }

    // Fetch orders from API and update KPIs and recent orders table
    private async Task LoadDashboardAsync()
    {
        try
        {
            var orders = await _orderApiService.GetOrdersAsync();
            RefreshDashboard(orders);
        }
        catch (Exception)
        {
            MessageBox.Show("Unable to load dashboard data. Please check the API connection.",
                "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Update KPI numbers and populate recent orders table
    private void RefreshDashboard(List<Order> orders)
    {
        if (IsDisposed || Disposing) return;

        var activeOrders = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

        lblTotalCount.Text = activeOrders.Count.ToString();
        lblPendingCount.Text = activeOrders.Count(o => o.Status == OrderStatus.Pending).ToString();
        lblPreparingCount.Text = activeOrders.Count(o => o.Status == OrderStatus.Preparing).ToString();
        lblReadyCount.Text = activeOrders.Count(o => o.Status == OrderStatus.Ready).ToString();
        lblCompletedCount.Text = activeOrders.Count(o => o.Status == OrderStatus.Completed).ToString();
        lblCompletedValue.Text = $"{activeOrders.Where(o => o.Status == OrderStatus.Completed).Sum(o => o.Total):N0} ETB";

        dgvRecentOrders.Rows.Clear();
        foreach (var order in orders.Take(5))
        {
            dgvRecentOrders.Rows.Add(
                order.OrderNumber.ToString(),
                order.CustomerName,
                $"Table {order.TableNumber}",
                order.CreatedAt.ToString("h:mm tt"),
                $"{order.Total:N0} ETB",
                order.Status.ToString()
            );
        }

        dgvRecentOrders.ClearSelection();
    }

    // New order button click (Visual Studio Designer)
    private void btnNewOrder_Click(object sender, EventArgs e)
    {
        Navigate(ViewType.NewOrder);
    }

    // Double click recent order row to open orders view
    private void dgvRecentOrders_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            Navigate(ViewType.Orders);
        }
    }

    private void pnlKpiTotal_Paint(object sender, PaintEventArgs e)
    {
    }
}
