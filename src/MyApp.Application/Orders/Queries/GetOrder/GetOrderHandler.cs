using MyApp.Domain.Orders;
using MyApp.Domain.Orders.Repositories;
using MyApp.SharedKernel.Cqrs;
using MyApp.SharedKernel.Results;

namespace MyApp.Application.Orders.Queries.GetOrder;

public sealed class GetOrderHandler(IOrderRepository orderRepository)
    : IQueryHandler<GetOrderQuery, GetOrderResponse>
{
    public async Task<Result<GetOrderResponse>> HandleAsync(
        GetOrderQuery query,
        CancellationToken cancellationToken = default)
    {
        Order? order = await orderRepository.GetByIdAsync(query.Id, cancellationToken);
        if (order is null)
            return Result.Failure<GetOrderResponse>(Error.NotFound("Order", query.Id));

        List<GetOrderItemResponse> items = order.Items.Select(i => new GetOrderItemResponse(
            i.ProductId, i.ProductName, i.Quantity, i.UnitPrice.Amount, i.LineTotal().Amount)).ToList();

        return new GetOrderResponse(
            order.Id,
            order.OrderNumber.Value,
            order.CustomerId,
            order.Status.Name,
            order.TotalAmount.Amount,
            order.Notes,
            items,
            order.CreatedAtUtc);
    }
}
