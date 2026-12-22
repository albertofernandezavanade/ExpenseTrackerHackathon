using System.Globalization;
using System.Text;
using ExpenseTracker.Api.Models;

namespace ExpenseTracker.Api.Services;

public static class ExpenseCsvExporter
{
    private static readonly UTF8Encoding Utf8WithBom = new(true);

    public static byte[] Export(IEnumerable<Expense> expenses)
    {
        var csv = new StringBuilder();
        csv.Append("Id,Date,Description,Category,Amount\r\n");

        foreach (var expense in expenses)
        {
            var fields = new[]
            {
                expense.Id.ToString("D"),
                expense.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                expense.Description,
                expense.Category,
                expense.Amount.ToString(CultureInfo.InvariantCulture)
            };

            csv.Append(string.Join(",", fields.Select(EscapeField)));
            csv.Append("\r\n");
        }

        var preamble = Utf8WithBom.GetPreamble();
        var content = Utf8WithBom.GetBytes(csv.ToString());
        var result = new byte[preamble.Length + content.Length];
        Buffer.BlockCopy(preamble, 0, result, 0, preamble.Length);
        Buffer.BlockCopy(content, 0, result, preamble.Length, content.Length);
        return result;
    }

    private static string EscapeField(string value)
    {
        var safeValue = StartsWithFormula(value) ? $"'{value}" : value;
        return $"\"{safeValue.Replace("\"", "\"\"")}\"";
    }

    private static bool StartsWithFormula(string value)
    {
        foreach (var character in value)
        {
            if (char.IsWhiteSpace(character) || char.IsControl(character))
            {
                continue;
            }

            return character is '=' or '+' or '-' or '@';
        }

        return false;
    }
}
