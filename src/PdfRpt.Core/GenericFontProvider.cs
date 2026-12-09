using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core;

/// <summary>
///     A Generic Font Class
/// </summary>
public class GenericFontProvider : IPdfFont
{
#if NET40
    private static readonly object _syncLock = new();
#else
    private static readonly Lock _syncLock = new();
#endif

    private readonly Font? _defaultFont;
    private readonly string? _defaultFontPath;
    private readonly Font? _mainFont;
    private readonly string? _mainFontPath;

    /// <summary>
    ///     Sets registered font's name.
    /// </summary>
    /// <param name="font">pdfRptFont should contain at least 2 fonts.</param>
    public GenericFontProvider(IPdfFont font)
    {
        if (font is null)
        {
            throw new ArgumentNullException(nameof(font));
        }

        _mainFont = font.Fonts[index: 0];
        _defaultFont = font.Fonts[index: 1];
        registerFonts(_mainFont.Familyname, _defaultFont.Familyname);
        setDefaults(font, _mainFont);
        setDefaults(font, _defaultFont);
        setDefaults(_mainFont);
    }

    /// <summary>
    ///     Sets registered font's name.
    /// </summary>
    /// <param name="mainFont">main font</param>
    /// <param name="defaultFont">default font</param>
    public GenericFontProvider(Font mainFont, Font defaultFont)
    {
        _mainFont = mainFont;
        _defaultFont = defaultFont;
        setDefaults(_mainFont);
        registerFonts(_mainFont.Familyname, _defaultFont.Familyname);
    }

    /// <summary>
    ///     Sets registered font's name
    /// </summary>
    /// <param name="mainFontPath">main font's path</param>
    /// <param name="defaultFontPath">default font's path</param>
    public GenericFontProvider(string mainFontPath, string defaultFontPath)
    {
        mainFontPath.CheckDirectoryExists();
        mainFontPath.CheckFileExists();

        defaultFontPath.CheckDirectoryExists();
        defaultFontPath.CheckFileExists();

        registerFonts(mainFontPath, defaultFontPath);
        _mainFontPath = mainFontPath;
        _defaultFontPath = defaultFontPath;
        defaultValues();
    }

    /// <summary>
    ///     Font's color
    /// </summary>
    public BaseColor? Color { get; set; }

    /// <summary>
    ///     Font's size
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    ///     Font's style
    /// </summary>
    public DocumentFontStyle Style { get; set; }

    /// <summary>
    ///     Available fonts list
    /// </summary>
    public IList<Font> Fonts => getFonts();

    /// <summary>
    ///     FontSelector will be used for processing the input text and creating the phrases
    /// </summary>
    public FontSelector FontSelector => getFontSelector();

    private void setDefaults(Font font)
    {
        Color = font.Color;
        Size = (int)font.Size;
        Style = (DocumentFontStyle)font.Style;
    }

    private static void setDefaults(IPdfFont baseFont, Font toFont)
    {
        toFont.Color = baseFont.Color;
        toFont.Size = baseFont.Size;
        toFont.SetStyle((int)baseFont.Style);
    }

    private static void registerFonts(string mainFontPath, string defaultFontPath)
    {
        lock (_syncLock)
        {
            if (!FontFactory.IsRegistered(mainFontPath))
            {
                FontFactory.Register(mainFontPath);
            }

            if (!FontFactory.IsRegistered(defaultFontPath))
            {
                FontFactory.Register(defaultFontPath);
            }
        }
    }

    private void defaultValues()
    {
        Color = BaseColor.Black;
        Size = 9;
        Style = DocumentFontStyle.Normal;
    }

    private List<Font> getFonts()
    {
        lock (_syncLock)
        {
            if (!string.IsNullOrEmpty(_mainFontPath) && !string.IsNullOrEmpty(_defaultFontPath))
            {
                return
                [
                    FontFactory.GetFont(_mainFontPath, BaseFont.IDENTITY_H, embedded: true,
                        Size, (int)Style, Color),
                    FontFactory.GetFont(_defaultFontPath, BaseFont.IDENTITY_H, embedded: true,
                        Size, (int)Style, Color)
                ];
            }

            if (_mainFont is null)
            {
                throw new InvalidOperationException(message: "_mainFont is null");
            }

            if (_defaultFont is null)
            {
                throw new InvalidOperationException(message: "_defaultFont is null");
            }

            return
            [
                FontFactory.GetFont(_mainFont.Familyname, BaseFont.IDENTITY_H, embedded: true,
                    Size, (int)Style, Color),
                FontFactory.GetFont(_defaultFont.Familyname, BaseFont.IDENTITY_H, embedded: true,
                    Size, (int)Style, Color)
            ];
        }
    }

    private FontSelector getFontSelector()
    {
        var fontSelector = new FontSelector();

        foreach (var font in Fonts)
        {
            fontSelector.AddFont(font);
        }

        return fontSelector;
    }
}
