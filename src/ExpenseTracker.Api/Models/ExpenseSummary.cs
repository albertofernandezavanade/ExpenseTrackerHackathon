namespace ExpenseTracker.Api.Models;

public sealed record ExpenseSummary(
    decimal TotalSpending,
    IReadOnlyDictionary<string, decimal> CategoryTotals);
