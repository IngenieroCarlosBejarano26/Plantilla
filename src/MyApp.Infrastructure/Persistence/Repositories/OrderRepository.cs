using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Orders;
using MyApp.Domain.Orders.Repositories;

namespace MyApp.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository(AppDbContext context) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Orders
            .Include("_items")
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Order?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default) =>
        await context.Orders
            .Include("_items")
            .FirstOrDefaultAsync(x => x.OrderNumber.Value == orderNumber, cancellationToken);

    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        IOrderedQueryable<Order> query = context.Orders.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc);
        int total = await query.CountAsync(cancellationToken);
        List<Order> items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default) =>
        await context.Orders.AddAsync(order, cancellationToken);

    public void Update(Order order) => context.Orders.Update(order);

    public void Remove(Order order) => context.Orders.Remove(order);
}
