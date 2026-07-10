using MyApp.SharedKernel.Abstractions;

namespace MyApp.Domain.Orders;

public sealed class OrderStatus(int id, string name) : Enumeration(id, name)
{
    public static readonly OrderStatus Pending = new(1, nameof(Pending));
    public static readonly OrderStatus Confirmed = new(2, nameof(Confirmed));
    public static readonly OrderStatus Shipped = new(3, nameof(Shipped));
    public static readonly OrderStatus Delivered = new(4, nameof(Delivered));
    public static readonly OrderStatus Cancelled = new(5, nameof(Cancelled));
}
