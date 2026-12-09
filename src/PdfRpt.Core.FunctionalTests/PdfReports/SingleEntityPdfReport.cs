using System.ComponentModel;
using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class SingleEntityPdfReport
{
    [TestMethod]
    public void Verify_SingleEntityPdfReport_Can_Be_Created()
    {
        var report = CreateSingleEntityPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateSingleEntityPdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.LeftToRight);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A4);

                doc.DocumentMetadata(new DocumentMetadata
                {
                    Author = "Vahid",
                    Application = "PdfRpt",
                    Keywords = " SingleEntity Rpt.",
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
                var doc = new DocumentInfo
                {
                    Id = 1,
                    Date = "1393/2/31",
                    Day = "چهار شنبه"
                };

                var listOfRows = new List<Rpt>();

                foreach (var property in doc.GetType().GetProperties())
                {
                    var attr = property.GetCustomAttributes(inherit: true)
                        .OfType<DisplayNameAttribute>()
                        .FirstOrDefault();

                    if (attr is null)
                    {
                        continue;
                    }

                    var value = property.GetValue(doc);

                    listOfRows.Add(new Rpt
                    {
                        Title = attr.DisplayName,
                        Value = value.ToSafeString()
                    });
                }

                dataSource.StronglyTypedList(listOfRows);
            })
            .MainTableSummarySettings(_ =>
            {
                /*summarySettings.OverallSummarySettings("Summary");
                summarySettings.PreviousPageSummarySettings("Previous Page Summary");
                summarySettings.PageSummarySettings("Page Summary");*/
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
                    column.PropertyName<Rpt>(x => x.Title);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Title");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Rpt>(x => x.Value);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Value", horizontalAlignment: HorizontalAlignment.Left);

                    column.Font(font =>
                    {
                        font.Size(value: 10);
                        font.Color(Color.Brown);
                    });
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Export(export =>
            {
                export.ToExcel();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
