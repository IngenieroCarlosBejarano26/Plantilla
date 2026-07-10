namespace MyApp.SharedKernel.Constants;

public static class CacheKeys
{
    public const string OrderPrefix = "order";
    public const string OrdersListPrefix = "orders:list";
    public const string CustomerPrefix = "customer";
    public const string CustomersListPrefix = "customers:list";
    public const string ProductPrefix = "product";
    public const string ProductsListPrefix = "products:list";

    public static string Order(Guid id) => $"{OrderPrefix}:{id}";
    public static string OrdersList(int page, int pageSize) => $"{OrdersListPrefix}:{page}:{pageSize}";
    public static string Customer(Guid id) => $"{CustomerPrefix}:{id}";
    public static string CustomersList(int page, int pageSize) => $"{CustomersListPrefix}:{page}:{pageSize}";
    public static string Product(Guid id) => $"{ProductPrefix}:{id}";
    public static string ProductsList(int page, int pageSize) => $"{ProductsListPrefix}:{page}:{pageSize}";
}
