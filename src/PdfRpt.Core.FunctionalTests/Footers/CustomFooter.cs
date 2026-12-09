using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FunctionalTests.Footers;

public class CustomFooter : IPageFooter
{
    private readonly PdfRunDirection _direction;
    private readonly Font _font;
    private readonly IPdfFont _pdfRptFont;
    private PdfContentByte? _pdfContentByte;
    private PdfTemplate? _template;

    public CustomFooter(IPdfFont pdfRptFont, PdfRunDirection direction)
    {
        _direction = direction;
        _pdfRptFont = pdfRptFont;
        _font = _pdfRptFont.Fonts[index: 0];
    }

    public void ClosingDocument(PdfWriter writer, Document document, IList<SummaryCellData>? columnCellsSummaryData)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is not set.");
        }

        _template.BeginText();
        _template.SetFontAndSize(_pdfRptFont.Fonts[index: 0].BaseFont, size: 8);
        _template.SetTextMatrix(x: 0, y: 0);
        _template.ShowText((writer.PageNumber - 1).ToString(CultureInfo.InvariantCulture));
        _template.EndText();
    }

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

        if (_pdfContentByte is null)
        {
            throw new InvalidOperationException(message: "_pdfContentByte is not set.");
        }

        var pageSize = document.PageSize;
        var text = string.Create(CultureInfo.InvariantCulture, $"Page {writer.PageNumber} / ");
        var textLen = _font.BaseFont.GetWidthPoint(text, _font.Size);
        var center = (pageSize.Left + pageSize.Right) / 2;
        var align = _direction == PdfRunDirection.RightToLeft ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT;

        ColumnText.ShowTextAligned(_pdfContentByte, align, new Phrase(text, _font),
            center, pageSize.GetBottom(margin: 25), rotation: 0,
            (int)_direction, arabicOptions: 0);

        var x = _direction == PdfRunDirection.RightToLeft ? center - textLen : center + textLen;
        _pdfContentByte.AddTemplate(_template, x, pageSize.GetBottom(margin: 25));
    }

    public void DocumentOpened(PdfWriter writer, IList<SummaryCellData>? columnCellsSummaryData)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        _pdfContentByte = writer.DirectContent;
        _template = _pdfContentByte.CreateTemplate(width: 50, height: 50);
    }
}
