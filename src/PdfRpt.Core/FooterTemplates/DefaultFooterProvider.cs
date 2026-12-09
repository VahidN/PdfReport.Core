using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FooterTemplates;

/// <summary>
///     A helper class/sample which demonstrates how to implement the IPdfRptCustomFooter to produce the pdfDoc's footer
/// </summary>
public class DefaultFooterProvider : IPageFooter
{
    private readonly PdfRunDirection _direction;
    private readonly IPdfFont _pdfRptFont;
    private readonly string _printDate;

    private PdfContentByte? _pdfContentByte;

    // we will put the final number of pages in a template
    private PdfTemplate? _totalPageCountTemplate;

    /// <summary>
    ///     Our DefaultFooter writes current date and page numbers at the bottom of the pages.
    /// </summary>
    /// <param name="pdfRptFont">Selected font</param>
    /// <param name="printDate">Current date</param>
    /// <param name="direction">rtl or ltr</param>
    public DefaultFooterProvider(IPdfFont pdfRptFont, string printDate, PdfRunDirection direction)
    {
        _pdfRptFont = pdfRptFont;
        _printDate = printDate;
        _direction = direction;
    }

    // Public Methods (3)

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

        var pageSize = addTotalPageNumebersTemplate(writer, document);
        addPrintDate(pageSize, _printDate);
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

    // Private Methods (4)

    private void addPrintDate(Rectangle pageSize, string printTime)
        => ColumnText.ShowTextAligned(_pdfContentByte, Element.ALIGN_RIGHT, _pdfRptFont.FontSelector.Process(printTime),
            pageSize.GetRight(margin: 40), pageSize.GetBottom(margin: 30), rotation: 0,
            (int)_direction, arabicOptions: 0);

    private Rectangle addTotalPageNumebersTemplate(PdfWriter writer, Document document)
    {
        var pageN = writer.PageNumber;
        var text = Invariant($"{pageN} / ");
        var len = _pdfRptFont.Fonts[index: 0].BaseFont.GetWidthPoint(text, fontSize: 8);

        var pageSize = document.PageSize;

        if (_pdfContentByte is null)
        {
            throw new InvalidOperationException(message: "_pdfContentByte is null");
        }

        _pdfContentByte.SetRgbColorFill(red: 100, green: 100, blue: 100);

        _pdfContentByte.BeginText();
        _pdfContentByte.SetFontAndSize(_pdfRptFont.Fonts[index: 0].BaseFont, size: 8);
        _pdfContentByte.SetTextMatrix(pageSize.GetLeft(margin: 40), pageSize.GetBottom(margin: 30));
        _pdfContentByte.ShowText(text);
        _pdfContentByte.EndText();

        _pdfContentByte.AddTemplate(_totalPageCountTemplate, pageSize.GetLeft(margin: 40) + len,
            pageSize.GetBottom(margin: 30));

        return pageSize;
    }

    private void initTemplate(PdfWriter writer)
    {
        _totalPageCountTemplate = writer.DirectContent.CreateTemplate(width: 50, height: 50);
        _pdfContentByte = writer.DirectContent;
    }

    private void setFinalPageNumber(PdfWriter writer)
    {
        if (_totalPageCountTemplate is null)
        {
            throw new InvalidOperationException(message: "_totalPageCountTemplate is null");
        }

        _totalPageCountTemplate.BeginText();
        _totalPageCountTemplate.SetFontAndSize(_pdfRptFont.Fonts[index: 0].BaseFont, size: 8);
        _totalPageCountTemplate.SetTextMatrix(x: 0, y: 0);
        _totalPageCountTemplate.ShowText(Invariant($"{writer.PageNumber - 1}"));
        _totalPageCountTemplate.EndText();
    }
}
