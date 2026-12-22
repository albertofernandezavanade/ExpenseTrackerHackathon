using System.Collections.Concurrent;
using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public sealed class BudgetService(ExpenseService expenseService)
{
    private readonly ConcurrentDictionary<string, MonthlyBudget> _budgets =
        new(StringComparer.Ordinal);

    public IReadOnlyList<MonthlyBudget> GetAll() =>
        _budgets.Values
            .OrderBy(budget => budget.Category, StringComparer.Ordinal)
            .ToArray();

    public MonthlyBudget Save(string category, decimal amount)
    {
        var budget = new MonthlyBudget(category, amount);
        _budgets[category] = budget;
        return budget;
    }

    public bool Delete(string category) =>
        _budgets.TryRemove(category, out _);

    public IReadOnlyList<BudgetStatusResponse> GetStatus()
    {
        var today = DateTime.Today;
        var startOfMonth = new DateOnly(today.Year, today.Month, 1);
        var endOfMonth = new DateOnly(
            today.Year,
            today.Month,
            DateTime.DaysInMonth(today.Year, today.Month));
        var spendingByCategory = expenseService
            .GetAll(startOfMonth, endOfMonth)
            .GroupBy(expense => expense.Category, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(expense => expense.Amount),
                StringComparer.Ordinal);

        return GetAll()
            .Select(budget =>
            {
                var spent = spendingByCategory.GetValueOrDefault(budget.Category);
                var percentage = CalculatePercentageUsed(spent, budget.Amount);
                var status = percentage switch
                {
                    < 80m => "Normal",
                    < 100m => "Warning",
                    100m => "Reached",
                    _ => "Exceeded"
                };

                return new BudgetStatusResponse(
                    budget.Category,
                    budget.Amount,
                    spent,
                    budget.Amount - spent,
                    percentage,
                    status);
            })
            .ToArray();
    }

    private static decimal CalculatePercentageUsed(decimal spent, decimal budget)
    {
        if (spent == 0)
        {
            return 0m;
        }

        try
        {
            return spent / budget * 100m;
        }
        catch (OverflowException)
        {
            return decimal.MaxValue;
        }
    }
}
