namespace MessengerLogger.Services.Orders.Utilities;

public static class OrderConfirmationText
{
    public static bool IsConfirmCommand(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var normalized = text.Trim();
        return normalized.Equals("confirm", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("confirmed", StringComparison.OrdinalIgnoreCase);
    }

    public static bool StartsWithConfirmCommand(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var normalized = text.Trim();
        return normalized.Equals("confirm", StringComparison.OrdinalIgnoreCase)
            || normalized.StartsWith("confirm:", StringComparison.OrdinalIgnoreCase)
            || normalized.StartsWith("confirm ", StringComparison.OrdinalIgnoreCase)
            || normalized.StartsWith("confirmed:", StringComparison.OrdinalIgnoreCase)
            || normalized.StartsWith("confirmed ", StringComparison.OrdinalIgnoreCase);
    }

    public static bool HasConfirmCommandLine(string? text) =>
        GetLines(text).Any(IsConfirmCommand);

    public static bool IsPaymentReceivedCommand(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var normalized = text.Trim();
        return normalized.Equals("received", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("payment received", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("paid", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("payment confirmed", StringComparison.OrdinalIgnoreCase);
    }

    public static IReadOnlyList<string> GetOrderInfoLines(string? text) =>
        GetLines(text)
            .Where(line => !IsConfirmCommand(line))
            .ToList();

    public static string RemoveConfirmCommand(string text)
    {
        var trimmed = text.Trim();
        foreach (var command in new[] { "confirmed:", "confirmed", "confirm:", "confirm" })
        {
            if (!trimmed.StartsWith(command, StringComparison.OrdinalIgnoreCase))
                continue;

            return trimmed[command.Length..].Trim([' ', ':', '-', '\r', '\n', '\t']);
        }

        return trimmed;
    }

    private static IEnumerable<string> GetLines(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        return text
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(line => !string.IsNullOrWhiteSpace(line));
    }
}
