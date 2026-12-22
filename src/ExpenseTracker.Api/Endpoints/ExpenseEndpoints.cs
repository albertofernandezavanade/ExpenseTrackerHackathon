using System.Globalization;
using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;

namespace ExpenseTracker.Api.Endpoints;

public static class ExpenseEndpoints
{
    public static IEndpointRouteBuilder MapExpenseEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var expenses = endpoints.MapGroup("/api/expenses");

        expenses.MapGet("/", (
            string? startDate,
            string? endDate,
            string? search,
            ExpenseService service) =>
        {
            var errors = ValidateFilters(
                startDate,
                endDate,
                out var parsedStartDate,
                out var parsedEndDate);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            return Results.Ok(service.GetAll(parsedStartDate, parsedEndDate, search));
        });

        expenses.MapGet("/export", (
            string? startDate,
            string? endDate,
            string? search,
            ExpenseService service) =>
        {
            var errors = ValidateFilters(
                startDate,
                endDate,
                out var parsedStartDate,
                out var parsedEndDate);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var csv = ExpenseCsvExporter.Export(
                service.GetAll(parsedStartDate, parsedEndDate, search));
            var fileName = $"expenses-{DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}.csv";
            return Results.File(csv, "text/csv; charset=utf-8", fileName);
        });

        expenses.MapGet("/summary", (ExpenseService service) =>
            Results.Ok(service.GetCurrentMonthSummary()));

        expenses.MapGet("/{id:guid}", (Guid id, ExpenseService service) =>
        {
            var expense = service.GetById(id);
            return expense is null ? Results.NotFound() : Results.Ok(expense);
        });

        expenses.MapPost("/", (CreateExpenseRequest request, ExpenseService service) =>
        {
            var errors = ValidateRequest(request);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var expense = service.Add(
                request.Amount,
                request.Category!,
                request.Date ?? DateTime.Today,
                request.Description!);

            return Results.Created($"/api/expenses/{expense.Id}", expense);
        });

        expenses.MapPut("/{id:guid}", (Guid id, CreateExpenseRequest request, ExpenseService service) =>
        {
            var errors = ValidateRequest(request);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            var expense = service.Update(
                id,
                request.Amount,
                request.Category!,
                request.Date ?? DateTime.Today,
                request.Description!);

            return expense is null ? Results.NotFound() : Results.Ok(expense);
        });

        expenses.MapDelete("/{id:guid}", (Guid id, ExpenseService service) =>
            service.Delete(id) ? Results.NoContent() : Results.NotFound());

        return endpoints;
    }

    private static Dictionary<string, string[]> ValidateRequest(CreateExpenseRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (request.Amount <= 0)
        {
            errors[nameof(request.Amount)] = ["Amount must be greater than zero."];
        }

        if (!ExpenseCategories.Contains(request.Category))
        {
            errors[nameof(request.Category)] =
                [$"Category must be one of: {string.Join(", ", ExpenseCategories.All)}."];
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            errors[nameof(request.Description)] = ["Description cannot be empty."];
        }

        return errors;
    }

    private static Dictionary<string, string[]> ValidateFilters(
        string? startDate,
        string? endDate,
        out DateOnly? parsedStartDate,
        out DateOnly? parsedEndDate)
    {
        var errors = new Dictionary<string, string[]>();
        ParseDateFilter(startDate, nameof(startDate), errors, out parsedStartDate);
        ParseDateFilter(endDate, nameof(endDate), errors, out parsedEndDate);

        if (parsedStartDate is not null &&
            parsedEndDate is not null &&
            parsedStartDate > parsedEndDate)
        {
            errors[nameof(endDate)] = ["End date must be on or after start date."];
        }

        return errors;
    }

    private static void ParseDateFilter(
        string? value,
        string parameterName,
        IDictionary<string, string[]> errors,
        out DateOnly? date)
    {
        date = null;
        if (value is null)
        {
            return;
        }

        if (DateOnly.TryParseExact(
                value,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var parsedDate))
        {
            date = parsedDate;
            return;
        }

        errors[parameterName] = [$"{parameterName} must use yyyy-MM-dd format."];
    }

    public sealed record CreateExpenseRequest(
        decimal Amount,
        string? Category,
        DateTime? Date,
        string? Description);
}
