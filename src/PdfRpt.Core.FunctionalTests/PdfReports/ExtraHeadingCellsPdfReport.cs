using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.CustomDataSources;
using PdfRpt.Core.FunctionalTests.Templates;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class ExtraHeadingCellsPdfReport
{
    [TestMethod]
    public void Verify_ExtraHeadingCellsPdfReport_Can_Be_Created()
    {
        var report = CreateExtraHeadingCellsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateExtraHeadingCellsPdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.LeftToRight);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A4);

                doc.DocumentMetadata(new DocumentMetadata
                {
                    Author = "Vahid",
                    Application = "PdfRpt",
                    Keywords = "Test",
                    Subject = "Test Rpt",
                    Title = "Test"
                });

                doc.Compression(new CompressionSettings
                {
                    EnableCompression = true,
                    EnableFullCompression = true
                });
            })
            .DefaultFonts(fonts =>
            {
                fonts.Path(TestUtils.GetVerdanaFontPath(), TestUtils.GetTahomaFontPath());
                fonts.Size(value: 9);
                fonts.Color(Color.Black);
            })
            .PagesFooter(footer =>
            {
                footer.DefaultFooter(DateTime.Now.ToString(format: "MM/dd/yyyy", CultureInfo.InvariantCulture));
            })
            .PagesHeader(header =>
            {
                header.CacheHeader(cache: true); // It's a default setting to improve the performance.

                header.DefaultHeader(defaultHeader =>
                {
                    defaultHeader.ImagePath(TestUtils.GetImagePath(fileName: "01.png"));
                    defaultHeader.Message(value: "Our new Rpt");
                });
            })
            .MainTableTemplate(template =>
            {
                template.CustomTemplate(new TransparentTemplate());
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.FitToContent);
            })
            .MainTableDataSource(dataSource =>
            {
                dataSource.Crosstab(DataGenerator.ContactsList(), topFieldsAreVariableInEachRow: true);
            })
            .MainTableColumns(columns =>
            {
                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "rowNo");
                    column.IsRowNumber(rowNumber: true);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 0);
                    column.HeaderCell(caption: "#"); //------- Main Header Row

                    column.AddHeadingCell(caption: "Contacts List",
                        mergeHeaderCell: true); //------- Extra Header Row - 1

                    column.AddHeadingCell(caption: "", mergeHeaderCell: false); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Id");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.HeaderCell(caption: "Id"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 1
                    column.AddHeadingCell(caption: "Person", mergeHeaderCell: true); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "FirstName");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.HeaderCell(caption: "Name"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 1
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "LastName");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.HeaderCell(caption: "Last Name"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 1
                    column.AddHeadingCell(caption: "", mergeHeaderCell: false); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Home");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.HeaderCell(caption: "Home"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 1
                    column.AddHeadingCell(caption: "Phones", mergeHeaderCell: true); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Office");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                    column.HeaderCell(caption: "Office"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 1
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Cell");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 6);
                    column.HeaderCell(caption: "Cell"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 1
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Fax");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 7);
                    column.HeaderCell(caption: "Fax"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 1
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true); //------- Extra Header Row - 2
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Export(export =>
            {
                export.ToExcel();
                export.ToXml();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
