using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.ColumnsItemsTemplates;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.Headers;

public class MasterDetailsHeaders : IPageHeader
{
    public IPdfFont? PdfRptFont { get; set; }

    public PdfGrid RenderingGroupHeader(Document pdfDoc, PdfWriter pdfWriter, IList<CellData>? newGroupInfo,
        IList<SummaryCellData>? summaryData)
    {
        var parentName = newGroupInfo.GetSafeStringValueOf(property: "ParentName");
        var parentLastName = newGroupInfo.GetSafeStringValueOf(property: "ParentLastName");
        var parentBirthDate = newGroupInfo.GetSafeStringValueOf(property: "ParentBirthDate");

        var table = new PdfGrid([1f, 5f])
        {
            WidthPercentage = 100
        };

        table.AddSimpleRow((cellData, cellProperties) =>
        {
            cellData.Value = "Name:";
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.PdfFontStyle = DocumentFontStyle.Bold;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        }, (cellData, cellProperties) =>
        {
            cellData.Value = parentName;
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        });

        table.AddSimpleRow((cellData, cellProperties) =>
        {
            cellData.Value = "Last Name:";
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.PdfFontStyle = DocumentFontStyle.Bold;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        }, (cellData, cellProperties) =>
        {
            cellData.Value = parentLastName;
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        });

        table.AddSimpleRow((cellData, cellProperties) =>
        {
            cellData.Value = "Birth Date:";
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.PdfFontStyle = DocumentFontStyle.Bold;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        }, (cellData, cellProperties) =>
        {
            cellData.Value = parentBirthDate;
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Left;
        });

        return table.AddBorderToTable(BaseColor.LightGray, spacingBefore: 5f);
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
            cellData.Value = "Family rpt";
            cellProperties.PdfFont = PdfRptFont;
            cellProperties.PdfFontStyle = DocumentFontStyle.Bold;
            cellProperties.HorizontalAlignment = HorizontalAlignment.Center;
        });

        return table.AddBorderToTable();
    }
}
