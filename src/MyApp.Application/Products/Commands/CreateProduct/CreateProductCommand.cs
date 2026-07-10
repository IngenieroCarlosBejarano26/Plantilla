using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Sku,
    decimal Price,
    int Stock,
    string? Description) : ICommand<CreateProductResponse>;
