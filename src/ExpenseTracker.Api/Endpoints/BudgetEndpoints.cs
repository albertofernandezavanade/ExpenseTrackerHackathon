using ExpenseTracker.Api.Models;
using ExpenseTracker.Api.Services;

namespace ExpenseTracker.Api.Endpoints;

public static class BudgetEndpoints
{
    public static IEndpointRouteBuilder MapBudgetEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var budgets = endpoints.MapGroup("/api/budgets");

        budgets.MapGet("/", (BudgetService service) =>
            Results.Ok(service.GetAll()));

        budgets.MapGet("/status", (BudgetService service) =>
            Results.Ok(service.GetStatus()));

        budgets.MapPut("/{category}", (
            string category,
            SetBudgetRequest? request,
            BudgetService service) =>
        {
            var errors = new Dictionary<string, string[]>();
            if (!ExpenseCategories.Contains(category))
            {
                errors[nameof(category)] =
                    [$"Category must be one of: {string.Join(", ", ExpenseCategories.All)}."];
            }

            if (request is null || request.Amount <= 0)
            {
                errors[nameof(SetBudgetRequest.Amount)] =
                    ["Budget amount must be greater than zero."];
            }

            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            return Results.Ok(service.Save(category, request!.Amount));
        });

        budgets.MapDelete("/{category}", (string category, BudgetService service) =>
        {
            if (!ExpenseCategories.Contains(category))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    [nameof(category)] =
                        [$"Category must be one of: {string.Join(", ", ExpenseCategories.All)}."]
                });
            }

            return service.Delete(category)
                ? Results.NoContent()
                : Results.NotFound();
        });

        return endpoints;
    }

    public sealed record SetBudgetRequest(decimal Amount);
}
