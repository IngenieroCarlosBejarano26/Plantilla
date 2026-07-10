using MyApp.Domain.Orders.ValueObjects;
using MyApp.Domain.Products.Events;
using MyApp.SharedKernel.Abstractions;
using MyApp.SharedKernel.Exceptions;

namespace MyApp.Domain.Products;

public sealed class Product : AggregateRoot<Guid>, IAuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public Money Price { get; private set; } = Money.Create(0);
    public int Stock { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAtUtc { get; private set; }
    public string? CreatedBy { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }
    public string? UpdatedBy { get; private set; }

    private Product() { }

    public static Product Create(string name, string sku, Money price, int stock, string? description, string? createdBy)
    {
        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative.", nameof(stock));

        Product product = new Product
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Sku = sku.Trim().ToUpperInvariant(),
            Price = price,
            Stock = stock,
            Description = description,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        product.RaiseDomainEvent(new ProductCreatedDomainEvent(product.Id, product.Name, product.Price.Amount));
        return product;
    }

    public void Update(string name, string sku, Money price, int stock, string? description, string? updatedBy)
    {
        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative.", nameof(stock));

        Name = name.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Price = price;
        Stock = stock;
        Description = description;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        RaiseDomainEvent(new ProductUpdatedDomainEvent(Id, Name));
    }

    public void ReduceStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        if (Stock < quantity)
            throw new ConflictException("Insufficient stock.");

        Stock -= quantity;
    }

    public void Deactivate(string? updatedBy)
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        RaiseDomainEvent(new ProductUpdatedDomainEvent(Id, Name));
    }

    public void MarkDeleted() =>
        RaiseDomainEvent(new ProductDeletedDomainEvent(Id, Name));
}
