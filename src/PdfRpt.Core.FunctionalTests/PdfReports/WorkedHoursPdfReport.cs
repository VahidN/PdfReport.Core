using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.AggregateFunctions;
using PdfRpt.Core.FunctionalTests.CustomDataSources;
using PdfRpt.Core.FunctionalTests.Templates;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class WorkedHoursPdfReport
{
    [TestMethod]
    public void Verify_WorkedHoursPdfReport_Can_Be_Created()
    {
        var report = CreateWorkedHoursPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateWorkedHoursPdfReport()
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
                    defaultHeader.Message(value: "Worked Hours Rpt.");
                });
            })
            .MainTableTemplate(template =>
            {
                template.CustomTemplate(new GradientTestTemplate());
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.FitToContent);
            })
            .MainTableDataSource(dataSource =>
            {
                var crossTabList = new PunchOutTimePivot().GetLogTimesPivotList();
                dataSource.Crosstab(crossTabList, topFieldsAreVariableInEachRow: true);
            })
            .MainTableAdHocColumnsConventions(conventions =>
            {
                conventions.ShowRowNumberColumn(show: true);
                conventions.RowNumberColumnCaption(caption: "#");

                conventions.AddColumnDisplayFormatFormula(name: "Date", data =>
                {
                    if (data is null)
                    {
                        return "-";
                    }

                    var date = DateTime.Parse(Invariant($"{data}"), CultureInfo.InvariantCulture);

                    return date.ToString(format: "MM/dd/yyyy", CultureInfo.InvariantCulture);
                });

                conventions.AddColumnAggregateFunction(name: "WorkedHours", new WorkedHoursSum());
            })
            .MainTableSummarySettings(summarySettings =>
            {
                summarySettings.OverallSummarySettings(label: "Summary");
                summarySettings.PreviousPageSummarySettings(label: "Previous Page Summary");
                summarySettings.PageSummarySettings(label: "Page Summary");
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
