using Microsoft.Extensions.Options;
using QuestPDF.Drawing;

namespace MessengerLogger.Services.Receipts;

public class ReceiptFontResolver
{
    private const string CustomFontFamily = "ReceiptMyanmar";
    private readonly ReceiptOptions _options;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<ReceiptFontResolver> _logger;
    private bool _initialized;
    private string _fontFamily = "Arial";

    public ReceiptFontResolver(
        IOptions<ReceiptOptions> options,
        IWebHostEnvironment environment,
        ILogger<ReceiptFontResolver> logger)
    {
        _options = options.Value;
        _environment = environment;
        _logger = logger;
    }

    public string FontFamily
    {
        get
        {
            EnsureInitialized();
            return _fontFamily;
        }
    }

    private void EnsureInitialized()
    {
        if (_initialized)
            return;

        _initialized = true;

        var fontPath = GetCandidateFontPaths().FirstOrDefault(File.Exists);
        if (fontPath is null)
        {
            _logger.LogWarning(
                "No Myanmar receipt font file was found. Configure Receipt:MyanmarFontPath for reliable Burmese PDF output.");
            return;
        }

        using var stream = File.OpenRead(fontPath);
        FontManager.RegisterFontWithCustomName(CustomFontFamily, stream);
        _fontFamily = CustomFontFamily;
        _logger.LogInformation("Registered receipt Myanmar font from {FontPath}", fontPath);
    }

    private IEnumerable<string> GetCandidateFontPaths()
    {
        if (!string.IsNullOrWhiteSpace(_options.MyanmarFontPath))
            yield return _options.MyanmarFontPath;

        yield return Path.Combine(_environment.ContentRootPath, "Fonts", "NotoSansMyanmar-Regular.ttf");
        yield return Path.Combine(_environment.ContentRootPath, "Fonts", "Pyidaungsu-Regular.ttf");
        yield return @"C:\Windows\Fonts\mmrtext.ttf";
        yield return @"C:\Windows\Fonts\mmrtextb.ttf";
        yield return @"C:\Windows\Fonts\NotoSansMyanmar-Regular.ttf";
        yield return "/usr/share/fonts/truetype/noto/NotoSansMyanmar-Regular.ttf";
        yield return "/usr/share/fonts/truetype/myanmar/Pyidaungsu-Regular.ttf";
    }
}
