using iTextSharp.text;
using iTextSharp.text.html.simpleparser;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     Properties of pages and groups headerds
/// </summary>
public class HeaderBasicProperties
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public HeaderBasicProperties()
    {
        BorderColor = BaseColor.LightGray;
        TableWidthPercentage = 100;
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
    ///     Defines styles for HTMLWorker, such as StyleSheet.LoadTagStyle(HtmlTags.IMG, HtmlTags.ALIGN, HtmlTags.ALIGN_CENTER)
    /// </summary>
    public StyleSheet? StyleSheet { get; set; }

    /// <summary>
    ///     Cells horizontal alignment value
    /// </summary>
    public HorizontalAlignment HorizontalAlignment { get; set; }

    /// <summary>
    ///     Message's font.
    /// </summary>
    public IPdfFont? PdfFont { get; set; }
}
