using System.Net;
using System.Globalization;
using System.Net.Http.Json;

namespace ExpenseTracker.Web.Services;

public sealed class ExpenseApiClient(HttpClient httpClient)
{
    public static IReadOnlyList<string> Categories { get; } =
        Array.AsReadOnly(
        [
            "Food",
            "Transport",
            "Entertainment",
            "Shopping",
            "Bills"
        ]);

    public async Task<IReadOnlyList<ExpenseResponse>> GetExpensesAsync(
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            BuildExpensesUri("api/expenses", startDate, endDate, search),
            cancellationToken);

        return await ReadResponseAsync<List<ExpenseResponse>>(
            response,
            cancellationToken);
    }

    public async Task<ExportedCsv> ExportExpensesCsvAsync(
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            BuildExpensesUri("api/expenses/export", startDate, endDate, search),
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        var contentDisposition = response.Content.Headers.ContentDisposition;
        var fileName = contentDisposition?.FileNameStar ?? contentDisposition?.FileName;
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new InvalidDataException(
                "The expense API did not provide an export filename.");
        }

        var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        if (content.Length == 0)
        {
            throw new InvalidDataException("The expense API returned an empty CSV file.");
        }

        return new ExportedCsv(fileName.Trim('"'), content);
    }

    public async Task<ExpenseSummaryResponse> GetSummaryAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            "api/expenses/summary",
            cancellationToken);

        return await ReadResponseAsync<ExpenseSummaryResponse>(
            response,
            cancellationToken);
    }

    public async Task<ExpenseResponse> CreateExpenseAsync(
        CreateExpenseRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/expenses",
            request,
            cancellationToken);

        return await ReadResponseAsync<ExpenseResponse>(
            response,
            cancellationToken);
    }

    public async Task<ExpenseResponse> UpdateExpenseAsync(
        Guid id,
        CreateExpenseRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"api/expenses/{id}",
            request,
            cancellationToken);

        return await ReadResponseAsync<ExpenseResponse>(
            response,
            cancellationToken);
    }

    public async Task DeleteExpenseAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(
            $"api/expenses/{id}",
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static string BuildExpensesUri(
        string endpoint,
        DateOnly? startDate,
        DateOnly? endDate,
        string? search)
    {
        var queryParameters = new List<string>();

        if (startDate is not null)
        {
            queryParameters.Add(
                $"startDate={Uri.EscapeDataString(startDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))}");
        }

        if (endDate is not null)
        {
            queryParameters.Add(
                $"endDate={Uri.EscapeDataString(endDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))}");
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            queryParameters.Add($"search={Uri.EscapeDataString(search)}");
        }

        return queryParameters.Count == 0
            ? endpoint
            : $"{endpoint}?{string.Join("&", queryParameters)}";
    }

    private static async Task<TResponse> ReadResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<TResponse>(
                   cancellationToken: cancellationToken)
               ?? throw new InvalidDataException(
                   "The expense API returned an empty response.");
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
        throw new ExpenseApiException(
            response.StatusCode,
            string.IsNullOrWhiteSpace(details)
                ? response.ReasonPhrase ?? "The API request failed."
                : details);
    }
}

public sealed record ExpenseResponse(
    Guid Id,
    decimal Amount,
    string Category,
    DateTime Date,
    string Description);

public sealed record ExpenseSummaryResponse(
    decimal TotalSpending,
    IReadOnlyDictionary<string, decimal> CategoryTotals);

public sealed record CreateExpenseRequest(
    decimal Amount,
    string Category,
    DateTime Date,
    string Description);

public sealed record ExportedCsv(string FileName, byte[] Content);

public sealed class ExpenseApiException(
    HttpStatusCode statusCode,
    string details)
    : Exception($"The expense API returned HTTP {(int)statusCode}: {details}")
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
