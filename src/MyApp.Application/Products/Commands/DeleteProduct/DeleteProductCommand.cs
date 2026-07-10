using MyApp.SharedKernel.Cqrs;

namespace MyApp.Application.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(Guid Id) : ICommand<DeleteProductResponse>;
