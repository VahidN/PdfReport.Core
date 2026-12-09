using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FooterTemplates;

/// <summary>
///     Defines dynamic footer of the pages.
/// </summary>
public class InlineFooterProvider : IPageFooter
{
    private Image? _totalPageCountImage;

    // we will put the final number of pages in a template
    private PdfTemplate? _totalPageCountTemplate;

    /// <summary>
    ///     Properties of page footers.
    /// </summary>
    public FooterBasicProperties? FooterProperties { get; set; }

    /// <summary>
    ///     Returns dynamic content of the page footer.
    /// </summary>
    public Func<FooterData, PdfGrid>? AddPageFooter { get; set; }

    /// <summary>
    ///     Fires before closing the document
    /// </summary>
    /// <param name="writer">PdfWriter</param>
    /// <param name="document">PDF Document</param>
    /// <param name="columnCellsSummaryData">List of all rows summaries data</param>
    public void ClosingDocument(PdfWriter writer, Document document, IList<SummaryCellData>? columnCellsSummaryData)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        setFinalPageNumber(writer);
    }

    /// <summary>
    ///     Fires when a page is finished, just before being written to the document.
    /// </summary>
    /// <param name="writer">PdfWriter</param>
    /// <param name="document">PDF Document</param>
    /// <param name="columnCellsSummaryData">List of all rows summaries data</param>
    public void PageFinished(PdfWriter writer, Document document, IList<SummaryCellData>? columnCellsSummaryData)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        if (document is null)
        {
            throw new ArgumentNullException(nameof(document));
        }

        if (AddPageFooter is null)
        {
            throw new InvalidOperationException(message: "AddPageFooter is null");
        }

        if (_totalPageCountImage is null)
        {
            throw new InvalidOperationException(message: "_totalPageCountImage is null");
        }

        var footerTable = AddPageFooter(new FooterData
        {
            PdfDoc = document,
            PdfWriter = writer,
            SummaryData = columnCellsSummaryData,
            CurrentPageNumber = writer.PageNumber,
            TotalPagesCountImage = _totalPageCountImage
        });

        if (FooterProperties is null)
        {
            throw new InvalidOperationException(message: "FooterProperties is null");
        }

        var table = new PdfGrid(numColumns: 1)
        {
            RunDirection = (int)FooterProperties.RunDirection,
            WidthPercentage = FooterProperties.TableWidthPercentage
        };

        var tableCell = new PdfPCell(footerTable)
        {
            Border = 0
        };

        table.AddCell(tableCell);

        var page = document.PageSize;

        table.SetTotalWidth([page.Width - document.LeftMargin - document.RightMargin]);

        table.WriteSelectedRows(rowStart: 0, rowEnd: -1, document.LeftMargin,
            document.BottomMargin - FooterProperties.SpacingBeforeTable, writer.DirectContent);
    }

    /// <summary>
    ///     Fires when the document is opened.
    /// </summary>
    /// <param name="writer">PdfWriter</param>
    /// <param name="columnCellsSummaryData">List of all rows summaries data</param>
    public void DocumentOpened(PdfWriter writer, IList<SummaryCellData>? columnCellsSummaryData)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        initTemplate(writer);
    }

    private void initTemplate(PdfWriter writer)
    {
        if (FooterProperties is null)
        {
            throw new InvalidOperationException(message: "FooterProperties is null");
        }

        _totalPageCountTemplate = writer.DirectContent.CreateTemplate(FooterProperties.TotalPagesCountTemplateWidth,
            FooterProperties.TotalPagesCountTemplateHeight);

        _totalPageCountImage = Image.GetInstance(_totalPageCountTemplate);
    }

    private void setFinalPageNumber(PdfWriter writer)
    {
        if (FooterProperties is null)
        {
            throw new InvalidOperationException(message: "FooterProperties is null");
        }

        var font = FooterProperties.PdfFont?.Fonts[index: 0] ??
                   throw new InvalidOperationException(message: "PdfFont is null");

        var text = Invariant($"{writer.PageNumber - 1}");
        var textLen = font.BaseFont.GetWidthPoint(text, font.Size);

        var x = FooterProperties.RunDirection == PdfRunDirection.LeftToRight
            ? 0
            : FooterProperties.TotalPagesCountTemplateWidth - textLen;

        if (_totalPageCountTemplate is null)
        {
            throw new InvalidOperationException(message: "_totalPageCountTemplate is null");
        }

        _totalPageCountTemplate.BeginText();
        _totalPageCountTemplate.SetFontAndSize(font.BaseFont, font.Size);
        _totalPageCountTemplate.SetTextMatrix(x, y: 0);
        _totalPageCountTemplate.ShowText(text);
        _totalPageCountTemplate.EndText();
    }
}
