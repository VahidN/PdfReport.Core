using System.Drawing;
using iTextSharp.text;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.ColumnItemsTemplates;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class PersianFontsListToPdfReport
{
    [TestMethod]
    public void Verify_PersianFontsListToPdfReport_Can_Be_Created()
    {
        var report = CreatePersianFontsListToPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreatePersianFontsListToPdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.RightToLeft);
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
                fonts.Path(Path.Combine(TestUtils.GetBaseDir(), path2: "fonts", path3: "irsans.ttf"),
                    TestUtils.GetVerdanaFontPath());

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
                    defaultHeader.Message(value: "Installed 'B ' fonts list");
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
                var listOfRows = new List<FontSample>();

                // Register all the fonts of a directory
                var fontsDir = Path.Combine(TestUtils.GetBaseDir(), path2: "fonts");
                FontFactory.RegisterDirectory(fontsDir);

                // Enumerate the current set of system fonts
                foreach (var fontName in FontFactory.RegisteredFonts)
                {
                    if (!fontName.StartsWith(value: "b ", StringComparison.InvariantCultureIgnoreCase))
                    {
                        continue;
                    }

                    listOfRows.Add(new FontSample
                    {
                        FontName = fontName,
                        EnglishTextSample = "Sample Text 1,2,3",
                        PersianTextSample = "نمونه متن 1,2,3"
                    });
                }

                dataSource.StronglyTypedList(listOfRows);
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
                    column.PropertyName<FontSample>(x => x.FontName);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Font name");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<FontSample>(x => x.EnglishTextSample);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Sample Text");
                    column.ColumnItemsTemplate(t => t.CustomTemplate(new FontsListCellTemplate(fontSize: 20)));
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<FontSample>(x => x.PersianTextSample);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "نمونه متن");
                    column.ColumnItemsTemplate(t => t.CustomTemplate(new FontsListCellTemplate(fontSize: 20)));
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
