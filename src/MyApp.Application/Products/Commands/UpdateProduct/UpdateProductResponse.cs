namespace MyApp.Application.Products.Commands.UpdateProduct;

public sealed record UpdateProductResponse(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    int Stock,
    string? Description,
    DateTime? UpdatedAtUtc);
