namespace MyApp.Application.Products.Queries.GetProduct;

public sealed record GetProductResponse(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    int Stock,
    string? Description,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
