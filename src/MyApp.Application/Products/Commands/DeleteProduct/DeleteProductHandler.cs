using MyApp.Application.Common.Interfaces;
using MyApp.Application.Common.Services;
using MyApp.Domain.Products;
using MyApp.Domain.Products.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Products.Commands.DeleteProduct;

public sealed class DeleteProductHandler(
    IProductRepository productRepository,
    ICurrentUserService currentUserService,
    IDomainEventPublisher domainEventPublisher,
    ICacheService cacheService) : ICommandHandler<DeleteProductCommand, DeleteProductResponse>
{
    public async Task<Result<DeleteProductResponse>> HandleAsync(
        DeleteProductCommand command,
        CancellationToken cancellationToken = default)
    {
        Product? product = await productRepository.GetByIdAsync(command.Id, cancellationToken);
        if (product is null)
            return Result.Failure<DeleteProductResponse>(Error.NotFound("Product", command.Id));

        product.Deactivate(currentUserService.UserId);
        product.MarkDeleted();
        await domainEventPublisher.PublishAsync(product.DomainEvents, cancellationToken);
        productRepository.Remove(product);
        product.ClearDomainEvents();

        await cacheService.RemoveAsync($"product:{product.Id}", cancellationToken);
        await cacheService.RemoveByPrefixAsync("products:list:", cancellationToken);

        return new DeleteProductResponse(product.Id, product.Name);
    }
}
