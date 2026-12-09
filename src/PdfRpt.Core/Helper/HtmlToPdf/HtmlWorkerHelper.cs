using System.util;
using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Helper.HtmlToPdf;

/// <summary>
///     Using iTextSharp's limited HTML to PDF capabilities.
/// </summary>
public class HtmlWorkerHelper
{
    /// <summary>
    ///     Custom HTML Element.
    /// </summary>
    public Image? PdfElement { get; set; }

    /// <summary>
    ///     The HTML to show.
    /// </summary>
    public required string Html { get; set; }

    /// <summary>
    ///     Defines styles for HTMLWorker.
    /// </summary>
    public StyleSheet? StyleSheet { get; set; }

    /// <summary>
    ///     Run direction, left-to-right or right-to-left.
    /// </summary>
    public PdfRunDirection RunDirection { get; set; }

    /// <summary>
    ///     Cells horizontal alignment value
    /// </summary>
    public HorizontalAlignment HorizontalAlignment { get; set; }

    /// <summary>
    ///     Custom font's definitions
    /// </summary>
    public required IPdfFont PdfFont { get; set; }

    /// <summary>
    ///     Using iTextSharp's limited HTML to PDF capabilities.
    /// </summary>
    public PdfPCell RenderHtml()
    {
        if (PdfFont is null)
        {
            throw new InvalidOperationException($"{nameof(PdfFont)} of the HTML section is null.");
        }

        var pdfCell = new PdfPCell
        {
            UseAscender = true,
            UseDescender = true,
            VerticalAlignment = Element.ALIGN_MIDDLE
        };

        applyStyleSheet();

        var unicodeFontProvider = FontFactoryImp.Instance;
        unicodeFontProvider.DefaultEmbedding = BaseFont.EMBEDDED;
        unicodeFontProvider.DefaultEncoding = BaseFont.IDENTITY_H;

        var props = new NullValueDictionary<string, object>
        {
            {
                "font_factory", unicodeFontProvider
            } // Always use Unicode fonts
        };

        if (PdfElement is not null)
        {
            props[key: "img_provider"] = new HtmlImageFactory(PdfElement);
        }

        using var reader = new StringReader(Html);

        foreach (var htmlElement in (List<IElement>)HtmlWorker.ParseToList(reader, StyleSheet, props))
        {
            applyRtlRunDirection(htmlElement);
            pdfCell.AddElement(htmlElement);
        }

        return pdfCell;
    }

    private void applyRtlRunDirection(IElement htmlElement)
    {
        if (RunDirection != PdfRunDirection.RightToLeft)
        {
            return;
        }

        if (htmlElement is not PdfPTable table)
        {
            return;
        }

        table.RunDirection = PdfWriter.RUN_DIRECTION_RTL;

        foreach (var row in table.Rows)
        {
            foreach (var cell in row.GetCells())
            {
                if (cell is null)
                {
                    continue;
                }

                cell.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            }
        }
    }

    private void applyStyleSheet()
    {
        StyleSheet ??= new StyleSheet();

        // set the default font's properties
        StyleSheet.LoadTagStyle(HtmlTags.BODY, HtmlTags.FONT, PdfFont.Fonts[index: 0].Familyname);

        StyleSheet.LoadTagStyle(HtmlTags.BODY, key: "size",
            string.Format(CultureInfo.InvariantCulture, format: "{0}pt", PdfFont.Fonts[index: 0].Size));

        StyleSheet.LoadTagStyle(HtmlTags.BODY, key: "encoding", value: "Identity-H");

        switch (HorizontalAlignment)
        {
            case HorizontalAlignment.Center:
                StyleSheet.LoadTagStyle(HtmlTags.IMAGE, HtmlTags.ALIGN, HtmlTags.ALIGN_CENTER);
                StyleSheet.LoadTagStyle(HtmlTags.BODY, HtmlTags.ALIGN, HtmlTags.ALIGN_CENTER);

                break;
            case HorizontalAlignment.Justified:
                StyleSheet.LoadTagStyle(HtmlTags.BODY, HtmlTags.ALIGN, HtmlTags.ALIGN_JUSTIFIED);

                break;
            case HorizontalAlignment.JustifiedAll:
                StyleSheet.LoadTagStyle(HtmlTags.BODY, HtmlTags.ALIGN, value: "JustifyAll");

                break;
            case HorizontalAlignment.Left:
                StyleSheet.LoadTagStyle(HtmlTags.BODY, HtmlTags.ALIGN, HtmlTags.ALIGN_LEFT);

                break;
            case HorizontalAlignment.Right:
                StyleSheet.LoadTagStyle(HtmlTags.BODY, HtmlTags.ALIGN, HtmlTags.ALIGN_RIGHT);

                break;
            default:
                StyleSheet.LoadTagStyle(HtmlTags.BODY, HtmlTags.ALIGN, HtmlTags.ALIGN_LEFT);

                break;
        }
    }
}
