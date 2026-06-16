using MessengerLogger.Models;
using Microsoft.Extensions.Options;

namespace MessengerLogger.Services.Receipts;

public class ReceiptStorage : IReceiptStorage
{
    private readonly ReceiptOptions _options;
    private readonly IWebHostEnvironment _environment;

    public ReceiptStorage(IOptions<ReceiptOptions> options, IWebHostEnvironment environment)
    {
        _options = options.Value;
        _environment = environment;
    }

    public async Task<string> SaveAsync(Order order, byte[] pdfBytes, CancellationToken cancellationToken)
    {
        var directory = GetOutputDirectory();
        Directory.CreateDirectory(directory);

        var path = Path.Combine(directory, GetFileName(order.Id));
        await File.WriteAllBytesAsync(path, pdfBytes, cancellationToken);
        return path;
    }

    public string GetRelativeUrl(int orderId) => $"/receipts/{GetFileName(orderId)}";

    public string GetPublicUrl(HttpRequest request, int orderId)
    {
        var configuredBaseUrl = _options.PublicBaseUrl?.TrimEnd('/');
        var baseUrl = string.IsNullOrWhiteSpace(configuredBaseUrl)
            ? $"{request.Scheme}://{request.Host}"
            : configuredBaseUrl;

        return $"{baseUrl}{GetRelativeUrl(orderId)}";
    }

    private string GetOutputDirectory()
    {
        if (!string.IsNullOrWhiteSpace(_options.OutputDirectory))
            return Path.GetFullPath(_options.OutputDirectory, _environment.ContentRootPath);

        return Path.Combine(_environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"), "receipts");
    }

    private static string GetFileName(int orderId) => $"order-{orderId}.pdf";
}
