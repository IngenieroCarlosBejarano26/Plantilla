using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Services;
using MyApp.Domain.Orders.ValueObjects;
using MyApp.Domain.Products;
using MyApp.Domain.Products.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Products.Commands.UpdateProduct;

public sealed class UpdateProductHandler(
    IProductRepository productRepository,
    ICurrentUserService currentUserService,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<UpdateProductCommand, UpdateProductResponse>
{
    public async Task<Result<UpdateProductResponse>> HandleAsync(
        UpdateProductCommand command,
        CancellationToken cancellationToken = default)
    {
        Product? product = await productRepository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return Result.Failure<UpdateProductResponse>(Error.NotFound("Product", command.Id));

        Product? existing = await productRepository.GetBySkuAsync(command.Sku, cancellationToken);
        if (existing is not null && existing.Id != command.Id)
            return Result.Failure<UpdateProductResponse>(Error.Conflict("Product.SkuExists", "A product with this SKU already exists."));

        Money price;
        try
        {
            price = Money.Create(command.Price);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<UpdateProductResponse>(Error.Validation("Product.InvalidInput", ex.Message));
        }

        product.Update(command.Name, command.Sku, price, command.Stock, command.Description, currentUserService.UserId);
        productRepository.Update(product);
        await domainEventPublisher.PublishAsync(product.DomainEvents, cancellationToken);
        product.ClearDomainEvents();

        await cacheService.RemoveAsync($"product:{product.Id}", cancellationToken);
        await cacheService.RemoveByPrefixAsync("products:list:", cancellationToken);

        return new UpdateProductResponse(
            product.Id,
            product.Name,
            product.Sku,
            product.Price.Amount,
            product.Stock,
            product.Description,
            product.UpdatedAtUtc);
    }
}
