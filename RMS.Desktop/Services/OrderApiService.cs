
using RMS.DTOs;

namespace RMS.Services;

public class OrderApiService
{
    public async Task<OrderResponseDto?> CreateOrderAsync(CreateOrderRequestDto request)
    {
        return await ApiClient.PostAsync<CreateOrderRequestDto, OrderResponseDto>(
            "api/Order",
            request);
    }
}
