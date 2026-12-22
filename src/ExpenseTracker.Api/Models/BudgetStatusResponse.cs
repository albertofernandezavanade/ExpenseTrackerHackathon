namespace ExpenseTracker.Api.Models;

public sealed record BudgetStatusResponse(
    string Category,
    decimal BudgetAmount,
    decimal SpentAmount,
    decimal RemainingAmount,
    decimal PercentageUsed,
    string Status);
