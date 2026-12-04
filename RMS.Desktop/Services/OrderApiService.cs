using RMS.DTOs;
using RMS.Models;

namespace RMS.Services;

public class OrderApiService
{
    public async Task<List<Order>> GetOrdersAsync()
    {
        var orders = await ApiClient.GetAsync<List<OrderResponseDto>>("api/Order");
        return orders?
            .Select(o => o.ToOrder())
            .OrderByDescending(o => o.OrderNumber)
            .ToList() ?? new List<Order>();
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        var order = await ApiClient.GetAsync<OrderResponseDto>($"api/Order/{id}");
        return order?.ToOrder();
    }

    public async Task<OrderResponseDto?> CreateOrderAsync(CreateOrderRequestDto request)
    {
        return await ApiClient.PostAsync<CreateOrderRequestDto, OrderResponseDto>(
            "api/Order",
            request);
    }

    public async Task UpdateOrderAsync(int id, UpdateOrderRequestDto request)
    {
        await ApiClient.PutAsync($"api/Order/{id}", request);
    }

    public async Task UpdateOrderStatusAsync(int id, OrderStatus status)
    {
        await ApiClient.PatchAsync($"api/Order/{id}/status", new { Status = status.ToString() });
    }

    public static bool CanAdvanceStatus(OrderStatus currentStatus, out OrderStatus? nextStatus)
    {
        nextStatus = currentStatus switch
        {
            OrderStatus.Pending => OrderStatus.Preparing,
            OrderStatus.Preparing => OrderStatus.Ready,
            OrderStatus.Ready => OrderStatus.Completed,
            _ => null
        };
        return nextStatus != null;
    }
}
