using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class AdHocNullableColumnsPdfReport
{
    [TestMethod]
    public void Verify_AdHocColumnsPdfReport_Can_Be_Created()
    {
        var report = CreateAdHocNullableColumnsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateAdHocNullableColumnsPdfReport()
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
                var listOfRows = new List<TestNullableEntity>
                {
                    new()
                    {
                        Id = 0,
                        NullableBoolean = null,
                        NullableDateTime = null
                    }
                };

                for (var i = 1; i <= 200; i++)
                {
                    listOfRows.Add(new TestNullableEntity
                    {
                        Id = i,
                        NullableBoolean = i % 2 != 0,
                        NullableDateTime = i % 2 == 0 ? null : DateTime.Now.AddDays(i)
                    });
                }

                dataSource.StronglyTypedList(listOfRows);
            })
            .MainTableSummarySettings(summary =>
            {
                summary.OverallSummarySettings(label: "Summary");
                summary.PreviousPageSummarySettings(label: "Previous Page Summary");
                summary.PageSummarySettings(label: "Page Summary");
            })
            .MainTableAdHocColumnsConventions(adHocColumns =>
            {
                adHocColumns.AddTypeDisplayFormatFormula(typeof(DateTime?),
                    data => ((DateTime?)data)?.ToString(format: "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));

                adHocColumns.AddTypeDisplayFormatFormula(typeof(bool?), data =>
                {
                    if (data is null)
                    {
                        return "";
                    }

                    return ((bool?)data).Value ? "Yes" : "No";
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
