using OrderService.Models;
using System.Text.Json;

namespace OrderService.Services
{
    public class ProductServiceClient
    {
        private readonly HttpClient _httpClient;
        public ProductServiceClient(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<Product?> GetProductAsync(int id)
        {
            var response = await _httpClient.GetAsync($"http://localhost:5001/api/products/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Product>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
    }
}
