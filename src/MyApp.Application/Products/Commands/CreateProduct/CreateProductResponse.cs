namespace MyApp.Application.Products.Commands.CreateProduct;

public sealed record CreateProductResponse(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    int Stock,
    string? Description,
    DateTime CreatedAtUtc);
