using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    int Stock,
    string? Description) : ICommand<UpdateProductResponse>;
