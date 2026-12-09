using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.ColumnsItemsTemplates;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.Headers;

public class WGHeaders : IPageHeader
{
    private int _groupNumber;

    public IPdfFont? PdfRptFont { get; set; }

    public PdfGrid RenderingGroupHeader(Document pdfDoc, PdfWriter pdfWriter, IList<CellData>? newGroupInfo,
        IList<SummaryCellData>? summaryData)
    {
        var groupName = newGroupInfo.GetSafeStringValueOf<Employee>(x => x.Department);
        var age = newGroupInfo.GetSafeStringValueOf<Employee>(x => x.Age);

        var table = new PdfGrid([1f, 1f])
        {
            WidthPercentage = 100
        };

        table.AddSimpleRow((cellData, cellProperties) =>
        {
            cellData.Value = "Department:";
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.PdfFontStyle = DocumentFontStyle.Bold;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        }, (cellData, cellProperties) =>
        {
            cellData.Value = groupName;
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        });

        table.AddSimpleRow((cellData, cellProperties) =>
        {
            cellData.Value = "Age:";
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.PdfFontStyle = DocumentFontStyle.Bold;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        }, (cellData, cellProperties) =>
        {
            cellData.Value = age;
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        });

        return table.AddBorderToTable(BaseColor.LightGray, _groupNumber++ == 0 ? 5f : 25f);
    }

    public PdfGrid RenderingReportHeader(Document pdfDoc, PdfWriter pdfWriter, IList<SummaryCellData>? summaryData)
    {
        var table = new PdfGrid(numColumns: 1)
        {
            WidthPercentage = 100
        };

        table.AddSimpleRow((cellData, cellProperties) =>
        {
            cellData.CellTemplate = new ImageFilePathField();
            cellData.Value = TestUtils.GetImagePath(fileName: "01.png");
            cellProperties.HorizontalAlignment = HorizontalAlignment.Center;
        });

        table.AddSimpleRow((cellData, cellProperties) =>
        {
            cellData.Value = "Grouping employees by department and age";
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.PdfFontStyle = DocumentFontStyle.Bold;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Center;
        });

        return table.AddBorderToTable();
    }
}
