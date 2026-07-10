using MyApp.Domain.Orders.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Orders.Queries.GetOrders;

public sealed class GetOrdersHandler(IOrderRepository orderRepository)
    : IQueryHandler<GetOrdersQuery, GetOrdersResponse>
{
    public async Task<Result<GetOrdersResponse>> HandleAsync(
        GetOrdersQuery query,
        CancellationToken cancellationToken = default)
    {
        (IReadOnlyList<Domain.Orders.Order>? orders, int total) = await orderRepository.GetPagedAsync(query.Page, query.PageSize, cancellationToken);

        List<OrderListItemResponse> items = orders.Select(o => new OrderListItemResponse(
            o.Id, o.OrderNumber.Value, o.CustomerId, o.Status.Name, o.TotalAmount.Amount, o.CreatedAtUtc)).ToList();

        int totalPages = (int)Math.Ceiling(total / (double)query.PageSize);

        return new GetOrdersResponse(items, query.Page, query.PageSize, total, totalPages);
    }
}
