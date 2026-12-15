using System.Net;
using System.Net.Http.Json;
using OrderService.DTOs;

namespace OrderService.Clients;

public class ProductClient
{
    private readonly HttpClient _httpClient;

    public ProductClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProductDto?> GetProductAsync(int id)
    {
        using var response = await _httpClient.GetAsync(
            $"api/products/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<ProductDto>();
    }
}