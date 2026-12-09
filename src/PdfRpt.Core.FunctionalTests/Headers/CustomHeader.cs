using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.Headers;

public class CustomHeader : IPageHeader
{
    private Image? _image;

    public PdfGrid? RenderingGroupHeader(Document pdfDoc, PdfWriter pdfWriter, IList<CellData>? newGroupInfo,
        IList<SummaryCellData>? summaryData)
        => null; // don't render anything.

    public PdfGrid? RenderingReportHeader(Document pdfDoc, PdfWriter pdfWriter, IList<SummaryCellData>? summaryData)
    {
        if (_image is null) //cache is empty
        {
            var templatePath = Path.Combine(TestUtils.GetBaseDir(), path2: "data", path3: "PdfHeaderTemplate.pdf");
            _image = pdfWriter.GetITextSharpImageFromPdfTemplate(templatePath);
        }

        var table = new PdfGrid(numColumns: 1);

        var cell = new PdfPCell(_image, fit: true)
        {
            Border = 0
        };

        table.AddCell(cell);

        return table;

        //Note: return null if you want to skip this callback and render nothing. Also in this case, you need to set the header.CacheHeader(cache: false) too.
    }
}
