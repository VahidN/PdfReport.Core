using System.Drawing;
using PdfRpt.Core.ColumnsItemsTemplates;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.DataSources;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class DynamicCrosstabPdfReport
{
    [TestMethod]
    public void Verify_DynamicCrosstabPdfReport_Can_Be_Created()
    {
        var report = CreateDynamicCrosstabPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateDynamicCrosstabPdfReport()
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
                    defaultHeader.Message(value: "Students Rpt.");
                    defaultHeader.RunDirection(PdfRunDirection.LeftToRight);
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
                var result = new List<StudentStat>();
                var rnd = new Random();

                for (var day = 1; day < 31; day++)
                {
                    for (var student = 1; student < 21; student++)
                    {
                        result.Add(new StudentStat
                        {
                            Id = student,
                            Date = new DateTime(year: 2011, month: 11, day),
                            IsPresent = rnd.Next(minValue: -1, maxValue: 1) == 0,
                            Name = string.Create(CultureInfo.InvariantCulture, $"Student {student}")
                        });
                    }
                }

                var list = result.Where(x => x.Date.Day is > 13 and < 19);

                var crossTabList = list.Pivot(x => new
                {
                    x.Id,
                    x.Name
                }, x1 => string.Create(CultureInfo.InvariantCulture, $"Day {x1.Date.Day}"), x2 => x2.First().IsPresent,
                x3
                    => new
                    {
                        IsPresent = x3.Count(x4 => x4.IsPresent),
                        IsNotPresent = x3.Count(x4 => !x4.IsPresent)
                    });

                dataSource.Crosstab(crossTabList);
            })
            .MainTableEvents(events =>
            {
                // How to change the captions of the HeaderRow
                events.RowStarted(args =>
                {
                    if (args.RowType == RowType.HeaderRow)
                    {
                        foreach (var item in args.PdfColumnsAttributes ?? [])
                        {
                            item.HeaderCell?.Caption = item.HeaderCell.Caption switch
                            {
                                "IsPresent" => "Present",
                                "IsNotPresent" => "Absent",
                                _ => item.HeaderCell.Caption
                            };
                        }
                    }
                });

                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .MainTableAdHocColumnsConventions(adHocColumnsConventions =>
            {
                adHocColumnsConventions.ShowRowNumberColumn(show: true);
                adHocColumnsConventions.RowNumberColumnCaption(caption: "#");

                adHocColumnsConventions.AddTypeColumnItemsTemplate(typeof(bool), new CheckmarkField
                {
                    CheckmarkFillColor = Color.Green,
                    CrossSignFillColor = Color.DarkRed
                });
            })
            .Export(export =>
            {
                export.ToExcel();
                export.ToXml();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
