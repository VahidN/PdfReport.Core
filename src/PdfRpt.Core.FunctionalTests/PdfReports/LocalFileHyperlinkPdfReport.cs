using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class LocalFileHyperlinkPdfReport
{
    [TestMethod]
    public void Verify_LocalFileHyperlinkPdfReport_Can_Be_Created()
    {
        var report = CreateLocalFileHyperlinkPdfReportPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateLocalFileHyperlinkPdfReportPdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.LeftToRight);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A4);

                doc.DocumentMetadata(new DocumentMetadata
                {
                    Author = "Vahid",
                    Application = "PdfRpt",
                    Keywords = "IList Rpt.",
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
                    defaultHeader.RunDirection(PdfRunDirection.LeftToRight);
                    defaultHeader.ImagePath(TestUtils.GetImagePath(fileName: "01.png"));
                    defaultHeader.Message(value: "Our new rpt.");
                });
            })
            .MainTableTemplate(template =>
            {
                template.BasicTemplate(BasicTemplate.ClassicTemplate);
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);
            })
            .MainTableDataSource(dataSource =>
            {
                var data = Directory.GetFiles(Directory.GetCurrentDirectory(), searchPattern: "*.*")
                    .Select(file => new
                    {
                        Name = Path.GetFileName(file),
                        File = new Uri(file).AbsoluteUri // Convert it to file:/// protocol
                    });

                dataSource.AnonymousTypeList(data);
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
                    column.Width(value: 1);
                    column.HeaderCell(caption: "#");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Name");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Left);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Name");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "File");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Left);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "File");

                    column.ColumnItemsTemplate(template =>
                    {
                        template.Hyperlink(Color.Blue, fontUnderline: true, textPropertyName: "Name",
                            navigationUrlPropertyName: "File");
                    });
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
