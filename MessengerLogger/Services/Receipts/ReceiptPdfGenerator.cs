using MessengerLogger.Models;
using Microsoft.Extensions.Options;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MessengerLogger.Services.Receipts;

public class ReceiptPdfGenerator : IReceiptPdfGenerator
{
    private readonly ReceiptFontResolver _fontResolver;
    private readonly HttpClient _httpClient;
    private readonly ILogger<ReceiptPdfGenerator> _logger;

    public ReceiptPdfGenerator(
        IOptions<ReceiptOptions> options,
        ReceiptFontResolver fontResolver,
        HttpClient httpClient,
        ILogger<ReceiptPdfGenerator> logger)
    {
        _ = options.Value;
        _fontResolver = fontResolver;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<byte[]> GenerateAsync(Order order, CancellationToken cancellationToken)
    {
        var fontFamily = _fontResolver.FontFamily;
        var products = GetProducts(order);
        var paymentProofImage = await DownloadPaymentProofImageAsync(order.PaymentImageUrl, cancellationToken);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5);
                page.Margin(28);
                page.DefaultTextStyle(x => x.FontFamily(fontFamily).FontSize(10).LineHeight(1.35f));

                page.Content().Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Text("Receipt").FontSize(16).SemiBold();
                    column.Item().AlignRight().Text($"Date: {order.ConfirmedAt:yyyy-MM-dd HH:mm}");

                    AddField(column, "Customer", order.RecipientName);
                    AddField(column, "Phone", order.PhoneNumber);
                    AddField(column, "Address", order.AddressLine);

                    column.Item().PaddingTop(6).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(28);
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderCell).Text("#");
                            header.Cell().Element(HeaderCell).Text("Product");
                        });

                        for (var index = 0; index < products.Count; index++)
                        {
                            table.Cell().Element(BodyCell).Text((index + 1).ToString());
                            table.Cell().Element(BodyCell).Text(products[index]);
                        }
                    });

                    AddTotal(column, order.Total);

                    if (!string.IsNullOrWhiteSpace(order.Remark))
                        AddField(column, "Remark", order.Remark);

                    AddPaymentProof(column, paymentProofImage);
                });
            });
        }).GeneratePdf();
    }

    private static void AddField(ColumnDescriptor column, string label, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        column.Item().Column(group =>
        {
            group.Item().Text(label).FontSize(8).FontColor(Colors.Grey.Darken2);
            group.Item().Text(value);
        });
    }

    private static IContainer HeaderCell(IContainer container) =>
        container.BorderBottom(1).BorderColor(Colors.Grey.Lighten1).PaddingVertical(5).DefaultTextStyle(x => x.SemiBold());

    private static IContainer BodyCell(IContainer container) =>
        container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(8);

    private static void AddTotal(ColumnDescriptor column, string? total)
    {
        if (string.IsNullOrWhiteSpace(total))
            return;

        column.Item().PaddingTop(4).Row(row =>
        {
            row.RelativeItem().Text("Total").SemiBold();
            row.RelativeItem().AlignRight().Text(total).SemiBold();
        });
    }

    private static void AddPaymentProof(ColumnDescriptor column, byte[]? imageBytes)
    {
        if (imageBytes is null)
            return;

        column.Item().PaddingTop(8).Column(group =>
        {
            group.Item().Text("Payment proof").FontSize(8).FontColor(Colors.Grey.Darken2);
            group.Item()
                .PaddingTop(4)
                .MaxHeight(260)
                .Image(imageBytes)
                .FitArea();
        });
    }

    private static IReadOnlyList<string> GetProducts(Order order)
    {
        var products = new[]
        {
            order.Product_1,
            order.Product_2,
            order.Product_3,
            order.Product_4,
            order.Product_5,
            order.Product_6,
            order.Product_7,
            order.Product_8,
            order.Product_9,
            order.Product_10
        }
        .Where(product => !string.IsNullOrWhiteSpace(product))
        .Select(product => product!)
        .ToList();

        if (products.Count > 0)
            return products;

        return ["-"];
    }

    private async Task<byte[]?> DownloadPaymentProofImageAsync(string? paymentImageUrl, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(paymentImageUrl))
            return null;

        try
        {
            using var response = await _httpClient.GetAsync(paymentImageUrl, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Payment proof image download failed. Status={StatusCode} Url={Url}",
                    (int)response.StatusCode,
                    paymentImageUrl);
                return null;
            }

            var mediaType = response.Content.Headers.ContentType?.MediaType;
            if (mediaType is not null && !mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    "Payment proof URL did not return an image. ContentType={ContentType} Url={Url}",
                    mediaType,
                    paymentImageUrl);
                return null;
            }

            return await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or OperationCanceledException)
        {
            if (ex is OperationCanceledException && cancellationToken.IsCancellationRequested)
                throw;

            _logger.LogWarning(ex, "Payment proof image download failed. Url={Url}", paymentImageUrl);
            return null;
        }
    }
}
