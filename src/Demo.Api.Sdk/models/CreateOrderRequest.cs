namespace Demo.Api.Sdk.Models;

public sealed record CreateOrderRequest(
    string ProductId,
    int Quantity);