using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Services;
using MyApp.Domain.Orders.ValueObjects;
using MyApp.Domain.Products;
using MyApp.Domain.Products.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Products.Commands.CreateProduct;

public sealed class CreateProductHandler(
    IProductRepository productRepository,
    ICurrentUserService currentUserService,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<CreateProductCommand, CreateProductResponse>
{
    public async Task<Result<CreateProductResponse>> HandleAsync(
        CreateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        Product? existing = await productRepository.GetBySkuAsync(command.Sku, cancellationToken);
        if (existing is not null)
            return Result.Failure<CreateProductResponse>(Error.Conflict("Product.SkuExists", "A product with this SKU already exists."));

        Money price;
        try
        {
            price = Money.Create(command.Price);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<CreateProductResponse>(Error.Validation("Product.InvalidInput", ex.Message));
        }

        Product product = Product.Create(command.Name, command.Sku, price, command.Stock, command.Description, currentUserService.UserId);
        await productRepository.AddAsync(product, cancellationToken);
        await domainEventPublisher.PublishAsync(product.DomainEvents, cancellationToken);
        product.ClearDomainEvents();

        await cacheService.RemoveByPrefixAsync("products:list:", cancellationToken);

        return new CreateProductResponse(
            product.Id,
            product.Name,
            product.Sku,
            product.Price.Amount,
            product.Stock,
            product.Description,
            product.CreatedAtUtc);
    }
}
