using System.Net.Http.Json;
using Demo.Api.Sdk.Models;

namespace Demo.Api.Sdk;

public sealed class DemoApiClient(HttpClient httpClient)
{
    public async Task<Product?> GetProductAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<Product>(
            $"/products/{Uri.EscapeDataString(id)}",
            cancellationToken);
    }

    public async Task<Order?> CreateOrderAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "/orders",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Order>(
            cancellationToken: cancellationToken);
    }
}