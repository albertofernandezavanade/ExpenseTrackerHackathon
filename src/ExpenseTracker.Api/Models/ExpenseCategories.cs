namespace ExpenseTracker.Api.Models;

public static class ExpenseCategories
{
    private static readonly HashSet<string> ValidCategories =
        new(StringComparer.Ordinal)
        {
            "Food",
            "Transport",
            "Entertainment",
            "Shopping",
            "Bills"
        };

    public static IReadOnlyCollection<string> All { get; } =
        Array.AsReadOnly(ValidCategories.ToArray());

    public static bool Contains(string? category) =>
        category is not null && ValidCategories.Contains(category);
}
