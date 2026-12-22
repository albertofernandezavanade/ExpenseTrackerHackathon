using System.Collections.Concurrent;
using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public sealed class ExpenseService
{
    private readonly ConcurrentDictionary<Guid, Expense> _expenses = new();

    public IReadOnlyList<Expense> GetAll(
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? search = null)
    {
        var searchTerm = search?.Trim();

        return _expenses.Values
            .Where(expense =>
                startDate is null ||
                DateOnly.FromDateTime(expense.Date) >= startDate.Value)
            .Where(expense =>
                endDate is null ||
                DateOnly.FromDateTime(expense.Date) <= endDate.Value)
            .Where(expense =>
                string.IsNullOrEmpty(searchTerm) ||
                expense.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(expense => expense.Date)
            .ToArray();
    }

    public Expense? GetById(Guid id) =>
        _expenses.TryGetValue(id, out var expense) ? expense : null;

    public Expense Add(
        decimal amount,
        string category,
        DateTime date,
        string description)
    {
        Expense expense;
        do
        {
            expense = new Expense(Guid.NewGuid(), amount, category, date, description);
        }
        while (!_expenses.TryAdd(expense.Id, expense));

        return expense;
    }

    public Expense? Update(
        Guid id,
        decimal amount,
        string category,
        DateTime date,
        string description)
    {
        while (_expenses.TryGetValue(id, out var existingExpense))
        {
            var updatedExpense = existingExpense with
            {
                Amount = amount,
                Category = category,
                Date = date,
                Description = description
            };

            if (_expenses.TryUpdate(id, updatedExpense, existingExpense))
            {
                return updatedExpense;
            }
        }

        return null;
    }

    public bool Delete(Guid id) =>
        _expenses.TryRemove(id, out _);

    public ExpenseSummary GetCurrentMonthSummary()
    {
        var today = DateTime.Today;
        var currentMonthExpenses = _expenses.Values
            .Where(expense =>
                expense.Date.Year == today.Year &&
                expense.Date.Month == today.Month)
            .ToArray();

        var categoryTotals = currentMonthExpenses
            .GroupBy(expense => expense.Category)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(expense => expense.Amount));

        return new ExpenseSummary(
            currentMonthExpenses.Sum(expense => expense.Amount),
            categoryTotals);
    }
}
