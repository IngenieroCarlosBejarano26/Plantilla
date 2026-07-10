using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Customers;
using MyApp.Domain.Customers.Repositories;

namespace MyApp.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository(AppDbContext context) : ICustomerRepository
{
    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.Customers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await context.Customers.FirstOrDefaultAsync(x => x.Email.Value == email.ToLowerInvariant(), cancellationToken);

    public async Task<(IReadOnlyList<Customer> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, CancellationToken cancellationToken = default)
    {
        IOrderedQueryable<Customer> query = context.Customers.AsNoTracking().OrderBy(x => x.LastName);
        int total = await query.CountAsync(cancellationToken);
        List<Customer> items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default) =>
        await context.Customers.AddAsync(customer, cancellationToken);

    public void Update(Customer customer) => context.Customers.Update(customer);

    public void Remove(Customer customer) => context.Customers.Remove(customer);
}
