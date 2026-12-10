namespace Demo.Api.Sdk.Models;

public sealed record Order(
    string OrderId,
    string ProductId,
    int Quantity,
    string Status);