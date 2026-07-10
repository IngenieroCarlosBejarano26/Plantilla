using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Products;
using MyApp.Domain.Products.Repositories;

namespace MyApp.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default) =>
        await context.Products.FirstOrDefaultAsync(x => x.Sku == sku.ToUpperInvariant(), cancellationToken);

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        IOrderedQueryable<Product> query = context.Products.AsNoTracking().OrderBy(x => x.Name);
        int total = await query.CountAsync(cancellationToken);
        List<Product> items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default) =>
        await context.Products.AddAsync(product, cancellationToken);

    public void Update(Product product) => context.Products.Update(product);

    public void Remove(Product product) => context.Products.Remove(product);
}
