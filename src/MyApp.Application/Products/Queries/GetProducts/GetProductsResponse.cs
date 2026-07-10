namespace MyApp.Application.Products.Queries.GetProducts;

public sealed record ProductListItemResponse(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    int Stock,
    bool IsActive,
    DateTime CreatedAtUtc);

public sealed record GetProductsResponse(
    IReadOnlyList<ProductListItemResponse> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
