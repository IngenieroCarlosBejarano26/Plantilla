namespace MyApp.SharedKernel.Extensions;

public static class DateTimeExtensions
{
    public static DateTime ToUtc(this DateTime dateTime) =>
        dateTime.Kind == DateTimeKind.Utc
            ? dateTime
            : DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);

    public static DateTime? ToUtc(this DateTime? dateTime) =>
        dateTime.HasValue ? dateTime.Value.ToUtc() : null;
}
