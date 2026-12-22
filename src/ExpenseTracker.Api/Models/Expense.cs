namespace ExpenseTracker.Api.Models;

public sealed record Expense(
    Guid Id,
    decimal Amount,
    string Category,
    DateTime Date,
    string Description);
