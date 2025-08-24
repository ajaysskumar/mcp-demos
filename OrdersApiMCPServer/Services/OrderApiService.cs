using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using OrdersApiMCPServer.Models;

namespace OrdersApiMCPServer.Services;

public class OrderApiService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public OrderApiService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _baseUrl = config["OrderApi:BaseUrl"] ?? "http://localhost:5114";
    }

    public async Task<IEnumerable<OrderUpdateDto>?> GetOrdersAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<OrderUpdateDto>>($"{_baseUrl}/api/Orders");
    }

    public async Task<OrderUpdateDto?> GetOrderByIdAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<OrderUpdateDto>($"{_baseUrl}/api/Orders/{id}");
    }

    public async Task<OrderUpdateDto?> CreateOrderAsync(OrderCreateDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/api/Orders", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<OrderUpdateDto>();
    }

    public async Task<bool> UpdateOrderAsync(Guid id, OrderUpdateDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/api/Orders/{id}", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteOrderAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"{_baseUrl}/api/Orders/{id}");
        return response.IsSuccessStatusCode;
    }
}
