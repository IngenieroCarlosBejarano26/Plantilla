namespace MyApp.SharedKernel.Extensions;

public static class EnumerableExtensions
{
    public static bool IsNullOrEmpty<T>(this IEnumerable<T>? source) =>
        source is null || !source.Any();

    public static IReadOnlyList<T> AsReadOnlyList<T>(this IEnumerable<T> source) =>
        source.ToList().AsReadOnly();
}
