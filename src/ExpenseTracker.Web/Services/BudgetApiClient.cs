using System.Net;
using System.Net.Http.Json;

namespace ExpenseTracker.Web.Services;

public sealed class BudgetApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<BudgetStatusResponse>> GetStatusesAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "api/budgets/status",
            cancellationToken);

        return await ReadResponseAsync<List<BudgetStatusResponse>>(
            response,
            cancellationToken);
    }

    public async Task<MonthlyBudgetResponse> SaveBudgetAsync(
        string category,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"api/budgets/{Uri.EscapeDataString(category)}",
            new SetBudgetRequest(amount),
            cancellationToken);

        return await ReadResponseAsync<MonthlyBudgetResponse>(
            response,
            cancellationToken);
    }

    public async Task DeleteBudgetAsync(
        string category,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(
            $"api/budgets/{Uri.EscapeDataString(category)}",
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task<TResponse> ReadResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TResponse>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidDataException(
                   "The budget API returned an empty response.");
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var details = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new BudgetApiException(
            response.StatusCode,
            string.IsNullOrWhiteSpace(details)
                ? response.ReasonPhrase ?? "The API request failed."
                : details);
    }
}

public sealed record MonthlyBudgetResponse(string Category, decimal Amount);

public sealed record BudgetStatusResponse(
    string Category,
    decimal BudgetAmount,
    decimal SpentAmount,
    decimal RemainingAmount,
    decimal PercentageUsed,
    string Status);

public sealed record SetBudgetRequest(decimal Amount);

public sealed class BudgetApiException(
    HttpStatusCode statusCode,
    string details)
    : Exception($"The budget API returned HTTP {(int)statusCode}: {details}")
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
