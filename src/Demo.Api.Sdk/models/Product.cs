namespace Demo.Api.Sdk.Models;

public sealed record Product(
    string Id,
    string Name,
    decimal Price,
    string? Description);