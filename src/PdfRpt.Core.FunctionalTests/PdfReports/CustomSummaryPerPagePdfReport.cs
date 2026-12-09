using System.Drawing;
using iTextSharp.text;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class CustomSummaryPerPagePdfReport
{
    [TestMethod]
    public void Verify_CustomSummaryPerPagePdfReport_Can_Be_Created()
    {
        var report = CreateCustomSummaryPerPagePdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateCustomSummaryPerPagePdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.LeftToRight);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A4);

                doc.DocumentMetadata(new DocumentMetadata
                {
                    Author = "Vahid",
                    Application = "PdfRpt",
                    Keywords = "CustomSummaryPerPage Rpt.",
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
                table.NumberOfDataRowsPerPage(rowsPerPage: 5);
            })
            .MainTableDataSource(dataSource =>
            {
                var listOfRows = new List<User>();

                for (var i = 0; i < 50; i++)
                {
                    listOfRows.Add(new User
                    {
                        Id = i,
                        LastName = string.Create(CultureInfo.InvariantCulture, $"LastName {i}"),
                        Name = string.Create(CultureInfo.InvariantCulture, $"Name {i}"),
                        Balance = i + 1000
                    });
                }

                dataSource.StronglyTypedList(listOfRows);
            })
            .MainTableSummarySettings(summarySettings =>
            {
                summarySettings.OverallSummarySettings(label: "Summary");
                summarySettings.PreviousPageSummarySettings(label: "Previous Page Summary");
                summarySettings.PageSummarySettings(label: "Page Summary");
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
                    column.PropertyName<User>(x => x.Id);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Id");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<User>(x => x.Name);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Name");

                    column.Font(font =>
                    {
                        font.Size(value: 10);
                        font.Color(Color.Brown);
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<User>(x => x.LastName);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Last Name");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<User>(x => x.Balance);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Balance");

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
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
                var page = 0;

                events.PageTableAdded(args =>
                {
                    page++;
                    var balanceData = args.LastOverallAggregateValueOf<User>(u => u.Balance);
                    var balance = double.Parse(balanceData, NumberStyles.AllowThousands, CultureInfo.InvariantCulture);

                    var others = Math.Round(balance * 1.8 / 100, MidpointRounding.AwayFromZero);
                    var tax = Math.Round(balance * 2.2 / 100, MidpointRounding.AwayFromZero);
                    var total = balance + tax + others;

                    var taxTable = new PdfGrid(args.Table?.RelativeWidths ??
                                               throw new InvalidOperationException(
                                                   message:
                                                   "RelativeWidths is null")); // Create a clone of the MainTable's structure

                    taxTable.WidthPercentage = args.Table.WidthPercentage;

                    if (page == 1)
                    {
                        taxTable.SpacingBefore = args.Table.FooterHeight;
                    }

                    taxTable.AddSimpleRow(null /* null = empty cell */, null, null,
                        (data, cellProperties) =>
                        {
                            data.Value = "tax";
                            cellProperties.PdfFont = args.PdfFont;
                            cellProperties.HorizontalAlignment = HorizontalAlignment.Right;
                        }, (data, cellProperties) =>
                        {
                            data.Value = string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", tax);
                            cellProperties.PdfFont = args.PdfFont;
                            cellProperties.BorderColor = BaseColor.LightGray;
                            cellProperties.ShowBorder = true;
                        });

                    taxTable.AddSimpleRow(null, null, null,
                        (data, cellProperties) =>
                        {
                            data.Value = "others";
                            cellProperties.PdfFont = args.PdfFont;
                            cellProperties.HorizontalAlignment = HorizontalAlignment.Right;
                        }, (data, cellProperties) =>
                        {
                            data.Value = string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", others);
                            cellProperties.PdfFont = args.PdfFont;
                            cellProperties.BorderColor = BaseColor.LightGray;
                            cellProperties.ShowBorder = true;
                        });

                    taxTable.AddSimpleRow(null, null, null,
                        (data, cellProperties) =>
                        {
                            data.Value = "Total";
                            cellProperties.PdfFont = args.PdfFont;
                            cellProperties.HorizontalAlignment = HorizontalAlignment.Right;
                        }, (data, cellProperties) =>
                        {
                            data.Value = string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", total);
                            cellProperties.PdfFont = args.PdfFont;
                            cellProperties.BorderColor = BaseColor.LightGray;
                            cellProperties.ShowBorder = true;
                        });

                    taxTable.AddSimpleRow(null, null, null,
                        null, (data, cellProperties) =>
                        {
                            data.Value = $"{total.NumberToText(Language.English)} $";
                            cellProperties.PdfFont = args.PdfFont;
                            cellProperties.BorderColor = BaseColor.LightGray;
                            cellProperties.ShowBorder = true;
                            cellProperties.PdfFontStyle = DocumentFontStyle.Bold;
                        });

                    args.PdfDoc.Add(taxTable);
                });
            })
            .Export(export =>
            {
                export.ToExcel();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
