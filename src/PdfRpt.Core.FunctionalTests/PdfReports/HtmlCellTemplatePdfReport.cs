using System.Drawing;
using System.Dynamic;
using iTextSharp.text;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class HtmlCellTemplatePdfReport
{
    [TestMethod]
    public void Verify_HtmlCellTemplatePdfReport_Can_Be_Created()
    {
        var report = CreateHtmlCellTemplatePdfReport().Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public PdfReport CreateHtmlCellTemplatePdfReport()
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
                    CompressionLevel = CompressionLevel.BestCompression,
                    EnableCompression = true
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
                header.DefaultHeader(defaultHeader =>
                {
                    defaultHeader.RunDirection(PdfRunDirection.LeftToRight);
                    defaultHeader.ImagePath(TestUtils.GetImagePath(fileName: "01.png"));
                    defaultHeader.Message(value: "Our new rpt.");
                });
            })
            .MainTableTemplate(template =>
            {
                template.BasicTemplate(BasicTemplate.SnowyPineTemplate);
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);

                table.MultipleColumnsPerPage(new MultipleColumnsPerPage
                {
                    ColumnsGap = 20,
                    ColumnsPerPage = 2,
                    ColumnsWidth = 250,
                    IsRightToLeft = false,
                    TopMargin = 7
                });
            })
            .MainTableDataSource(dataSource =>
            {
                var users = new List<ExpandoObject>();

                var rnd = new Random();

                for (var i = 0; i < 100; i++)
                {
                    var photo = Path.Combine(TestUtils.GetBaseDir(), path2: "Images",
                        string.Create(CultureInfo.InvariantCulture, $"{rnd.Next(minValue: 1, maxValue: 5):00}.png"));

                    dynamic user = new ExpandoObject();
                    user.User = string.Create(CultureInfo.InvariantCulture, $"User {i}");
                    user.Month = rnd.Next(minValue: 1, maxValue: 12);
                    user.Salary = rnd.Next(minValue: 400, maxValue: 2000);
                    user.Photo = photo;

                    users.Add(user);
                }

                dataSource.DynamicData(users);
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");

                events.CellCreated(args =>
                {
                    //change the background color of the cell based on the value
                    if (args is { RowType: RowType.DataTableRow, Cell.RowData.Value: decimal and <= 1000 })
                    {
                        args.Cell.BasicProperties?.BackgroundColor = BaseColor.Cyan;
                    }
                });
            })
            .MainTableSummarySettings(summary =>
            {
                summary.OverallSummarySettings(label: "Summary");
                summary.PreviousPageSummarySettings(label: "Previous Col. Summary");
                summary.PageSummarySettings(label: "Page Summary");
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
                    column.PropertyName(name: "User");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "User");

                    column.CalculatedField(list =>
                    {
                        var user = list.GetSafeStringValueOf(property: "User");
                        var photo = list.GetSafeStringValueOf(property: "Photo");
                        var image = $"<img src='{photo}' />";

                        return $"""
                                <table style='width: 100%; font-size:9pt;'>
                                												<tr>
                                													<td align='center'>{user}</td>
                                												</tr>
                                												<tr>
                                													<td align='center'>{image}</td>
                                												</tr>
                                									   </table>

                                """;
                    });

                    column.ColumnItemsTemplate(template =>
                    {
                        template.Html();
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Month");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Month");

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.ConditionalFormatFormula(list =>
                        {
                            var cellValue = int.Parse(list.GetSafeStringValueOf(property: "Month", nullValue: "0"),
                                CultureInfo.InvariantCulture);

                            if (cellValue == 7)
                            {
                                return new CellBasicProperties
                                {
                                    PdfFontStyle = DocumentFontStyle.Bold | DocumentFontStyle.Underline,
                                    FontColor = new BaseColor(Color.Brown.ToArgb()),
                                    BackgroundColor = new BaseColor(Color.Yellow.ToArgb())
                                };
                            }

                            return new CellBasicProperties
                            {
                                PdfFontStyle = DocumentFontStyle.Normal
                            };
                        });
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Salary");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Salary");

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.DisplayFormatFormula(obj => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                            ? ""
                            : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj));
                    });

                    column.AggregateFunction(aggregateFunction =>
                    {
                        aggregateFunction.NumericAggregateFunction(AggregateFunction.Sum);

                        aggregateFunction.DisplayFormatFormula(obj
                            => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                                ? ""
                                : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj));
                    });
                });
            })
            .Export(export =>
            {
                export.ToXml();
                export.ToExcel();
            });
}
