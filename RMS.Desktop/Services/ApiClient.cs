
using System.Net.Http.Json;
using RMS.Models;

namespace RMS.Services;

public static class ApiClient
{
    public static StaffMember? CurrentUser { get; set; }

    private static readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("https://localhost:7291/")
    };

    public static async Task<T?> GetAsync<T>(string endpoint)
    {
        return await _httpClient.GetFromJsonAsync<T>(endpoint);
    }

    public static async Task<TResponse?> PostAsync<TRequest, TResponse>(
        string endpoint,
        TRequest data)
    {
        using var response = await _httpClient.PostAsJsonAsync(endpoint, data);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResponse>();
    }

    public static async Task PutAsync<TRequest>(
        string endpoint,
        TRequest data)
    {
        using var response = await _httpClient.PutAsJsonAsync(endpoint, data);
        response.EnsureSuccessStatusCode();
    }

    public static async Task PatchAsync<TRequest>(
        string endpoint,
        TRequest data)
    {
        using var response = await _httpClient.PatchAsJsonAsync(endpoint, data);
        response.EnsureSuccessStatusCode();
    }
}
