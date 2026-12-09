using iTextSharp.text;
using PdfRpt.Core.FluentInterface;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     Properties of pages and groups headerds
/// </summary>
public class XHeaderBasicProperties
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public XHeaderBasicProperties()
    {
        BorderColor = BaseColor.LightGray;
        TableWidthPercentage = 100;

        try
        {
            PdfFont = new GenericFontProviderBuilder().GenericFontProvider;
        }
        catch
        {
            // fine!
        }
    }

    /// <summary>
    ///     Width percentage of the table. Its default value is 100.
    /// </summary>
    public float TableWidthPercentage { get; set; }

    /// <summary>
    ///     Spacing before each table.
    /// </summary>
    public float SpacingBeforeTable { get; set; }

    /// <summary>
    ///     Adds a border to an existing PdfGrid.
    /// </summary>
    public bool ShowBorder { get; set; }

    /// <summary>
    ///     Border's Color. Its default value is BaseColor.LIGHT_GRAY.
    /// </summary>
    public BaseColor BorderColor { get; set; }

    /// <summary>
    ///     A Possible run direction value, left-to-right or right-to-left.
    /// </summary>
    public PdfRunDirection RunDirection { get; set; }

    /// <summary>
    ///     Optional external CSS files.
    /// </summary>
    public IList<string>? CssFilesPath { get; set; }

    /// <summary>
    ///     Optional inline CSS content.
    /// </summary>
    public string? InlineCss { get; set; }

    /// <summary>
    ///     Optional images directory path.
    /// </summary>
    public string? ImagesPath { get; set; }

    /// <summary>
    ///     Message's font.
    /// </summary>
    public IPdfFont? PdfFont { get; set; }
}
