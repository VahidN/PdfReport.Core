using System.Drawing;
using iTextSharp.text;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class AccountingBalanceColumnPdfReport
{
    [TestMethod]
    public void Verify_AccountingBalanceColumnPdfReport_Can_Be_Created()
    {
        var report = CreateAccountingBalanceColumnPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateAccountingBalanceColumnPdfReport()
    {
        // Balance of each row = Balance of the previous row + current row's credit - current row's debit
        long lastBalance = 0;

        return new PdfReport().DocumentPreferences(doc =>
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

                    defaultHeader.Message("Accounting Rpt.\n" +
                                          "Balance of each row = Balance of the previous row + current row's credit - current row's debit");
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
                var listOfRows = new List<Payment>();

                for (var i = 1; i < 20; i++)
                {
                    listOfRows.Add(new Payment
                    {
                        Id = i,
                        Credit = i % 2 == 0 ? 1000 * i : 0,
                        Debit = i % 2 == 0 ? 0 : 2000 * i,
                        UnitPrice = 3000 + i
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
                    column.PropertyName<Payment>(x => x.UnitPrice);
                    column.HeaderCell(caption: "UnitPrice ($)");

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.DisplayFormatFormula(obj => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                            ? ""
                            : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj));
                    });

                    column.Width(value: 2);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Payment>(x => x.Credit);
                    column.HeaderCell(caption: "Credit ($)");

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

                    column.Width(value: 2);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Payment>(x => x.Debit);
                    column.HeaderCell(caption: "Debit ($)");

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

                    column.Width(value: 2);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "C.F.1");
                    column.HeaderCell(caption: "Balance ($)");
                    column.Width(value: 3);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.DisplayFormatFormula(obj => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                            ? ""
                            : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", Math.Abs((long)obj)));

                        template.ConditionalFormatFormula(list =>
                        {
                            var currentRowCredit = (long?)list.GetValueOf<Payment>(x => x.Credit);

                            if (currentRowCredit > 0)
                            {
                                return new CellBasicProperties
                                {
                                    FontColor = new BaseColor(Color.Brown.ToArgb()),
                                    HorizontalAlignment = HorizontalAlignment.Right
                                };
                            }

                            return new CellBasicProperties
                            {
                                PdfFontStyle = DocumentFontStyle.Normal
                            };
                        });
                    });

                    column.CalculatedField(list =>
                    {
                        if (list is null)
                        {
                            return "";
                        }

                        var currentRowCredit = (long?)list.GetValueOf<Payment>(x => x.Credit) ?? 0;
                        var currentRowDebit = (long?)list.GetValueOf<Payment>(x => x.Debit) ?? 0;
                        lastBalance = lastBalance + currentRowCredit - currentRowDebit;

                        return lastBalance;
                    });

                    column.AggregateFunction(aggregateFunction =>
                    {
                        // just adds an empty cell for events processing
                        aggregateFunction.NumericAggregateFunction(AggregateFunction.Sum);

                        aggregateFunction.DisplayFormatFormula(obj
                            => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                                ? ""
                                : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}",
                                    Math.Abs(Convert.ToInt64(
                                        obj.ToSafeString()
                                            .Replace(oldValue: ",", newValue: "", StringComparison.Ordinal),
                                        CultureInfo.InvariantCulture))));
                    });

                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "C.F.2");
                    column.HeaderCell(caption: "Status");
                    column.Width(value: 3);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);

                    column.CalculatedField(_ =>
                    {
                        if (lastBalance > 0)
                        {
                            return "Deb.";
                        }

                        return "Cred.";
                    });

                    column.AggregateFunction(aggregateFunction =>
                    {
                        // just adds an empty cell for events processing
                        aggregateFunction.NumericAggregateFunction(AggregateFunction.Empty);
                    });

                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");

                events.CellCreated(args =>
                {
                    if (args.CellType is CellType.PreviousPageSummaryCell or CellType.PageSummaryCell or
                            CellType.SummaryRowCell && args.TableRowData is not null &&
                        string.Equals(args.Cell?.RowData?.PropertyName, b: "C.F.2", StringComparison.Ordinal))
                    {
                        var summaryRowCredit = args.TableRowData.FirstOrDefault(x => x.PropertyName == "Credit");
                        var summaryRowDebit = args.TableRowData.FirstOrDefault(x => x.PropertyName == "Debit");

                        if (summaryRowCredit is not null && summaryRowDebit is not null)
                        {
                            args.Cell?.RowData?.FormattedValue =
                                summaryRowCredit.PropertyValue.ToSafeDouble() >
                                summaryRowDebit.PropertyValue.ToSafeDouble()
                                    ? "Deb."
                                    : "Cred.";
                        }
                    }
                });
            })
            .Export(export =>
            {
                export.ToExcel();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
    }
}
