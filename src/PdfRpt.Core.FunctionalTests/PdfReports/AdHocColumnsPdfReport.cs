using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.CustomDataSources;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class AdHocColumnsPdfReport
{
    [TestMethod]
    public void Verify_AdHocColumnsPdfReport_Can_Be_Created()
    {
        var report = CreateAdHocColumnsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateAdHocColumnsPdfReport()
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
                    defaultHeader.RunDirection(PdfRunDirection.LeftToRight);
                    defaultHeader.ImagePath(TestUtils.GetImagePath(fileName: "01.png"));
                    defaultHeader.Message(value: "Our new rpt.");
                });
            })
            .MainTableTemplate(template =>
            {
                template.BasicTemplate(BasicTemplate.SilverTemplate);
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);
            })
            .MainTableDataSource(dataSource =>
            {
                dataSource.CustomDataSource(() => new SqliteDataReaderDataSource(
                    $"Data Source={Path.Combine(TestUtils.GetBaseDir(), path2: "data", path3: "blogs.sqlite")}",
                    sql: """
                         SELECT [url] as 'Url', [name] as 'Name', [NumberOfPosts] as 'Number Of Posts', [AddDate] as 'Add Date'
                                                         FROM [tblBlogs]
                                                         WHERE [NumberOfPosts]>=@p1
                         """, 10));
            })
            .MainTableSummarySettings(summary =>
            {
                summary.OverallSummarySettings(label: "Summary");
                summary.PreviousPageSummarySettings(label: "Previous Page Summary");
                summary.PageSummarySettings(label: "Page Summary");
            })
            .MainTableAdHocColumnsConventions(adHocColumns =>
            {
                //We want sum of the int columns
                adHocColumns.AddTypeAggregateFunction(typeof(long), new AggregateProvider(AggregateFunction.Sum)
                {
                    DisplayFormatFormula = obj => obj is null
                        ? ""
                        : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj)
                });

                //We want to dispaly all of the dateTimes as dd/MM/yyyy HH:mm
                adHocColumns.AddTypeDisplayFormatFormula(typeof(DateTime), data =>
                {
                    return ((DateTime?)data)?.ToString(format: "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                });

                adHocColumns.ShowRowNumberColumn(show: true);
                adHocColumns.RowNumberColumnCaption(caption: "#");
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
