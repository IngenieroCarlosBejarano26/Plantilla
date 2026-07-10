using System.Reflection;

namespace MyApp.SharedKernel.Abstractions;

public abstract class Enumeration(int id, string name) : IComparable
{
    public int Id { get; } = id;
    public string Name { get; } = name;

    public override string ToString() => Name;

    public static IEnumerable<T> GetAll<T>() where T : Enumeration =>
        typeof(T)
            .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(field => field.GetValue(null))
            .Cast<T>();

    public override bool Equals(object? obj)
    {
        if (obj is not Enumeration otherValue)
        {
            return false;
        }

        bool typeMatches = GetType() == obj.GetType();
        bool valueMatches = Id.Equals(otherValue.Id);

        return typeMatches && valueMatches;
    }

    public override int GetHashCode() => Id.GetHashCode();

    public int CompareTo(object? other) =>
        other is Enumeration otherEnumeration
            ? Id.CompareTo(otherEnumeration.Id)
            : throw new ArgumentException($"Object is not an {nameof(Enumeration)}");

    public static T FromId<T>(int id) where T : Enumeration =>
        Parse<T, int>(id, "id", item => item.Id == id);

    public static T FromName<T>(string name) where T : Enumeration =>
        Parse<T, string>(name, "name", item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase));

    private static T Parse<T, TValue>(TValue value, string description, Func<T, bool> predicate)
        where T : Enumeration
    {
        T? matchingItem = GetAll<T>().FirstOrDefault(predicate);

        return matchingItem ?? throw new InvalidOperationException(
            $"'{value}' is not a valid {description} in {typeof(T)}");
    }
}
