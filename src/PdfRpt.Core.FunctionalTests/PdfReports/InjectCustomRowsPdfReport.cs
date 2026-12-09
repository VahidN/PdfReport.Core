using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.CustomDataSources;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class InjectCustomRowsPdfReport
{
    [TestMethod]
    public void Verify_InjectCustomRowsPdfReport_Can_Be_Created()
    {
        var report = CreateInjectCustomRowsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateInjectCustomRowsPdfReport()
    {
        var row = 0;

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
                    defaultHeader.ImagePath(TestUtils.GetImagePath(fileName: "01.png"));
                    defaultHeader.Message(value: "Our new rpt.");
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
                table.NumberOfDataRowsPerPage(rowsPerPage: 5);
            })
            .MainTableDataSource(dataSource =>
            {
                var listOfRows = InjectCustomRowsDataSource.MyTransactions();
                dataSource.AnonymousTypeList(listOfRows);
            })
            .MainTableSummarySettings(summarySettings =>
            {
                summarySettings.OverallSummarySettings(label: "Total");
                summarySettings.PreviousPageSummarySettings(label: "Pervious Page Summary");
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
                    column.PropertyName(name: "Id");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Id");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Date");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Date");

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.DisplayFormatFormula(obj => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                            ? ""
                            : ((DateTime)obj).ToString(format: "MM/dd/yyyy", CultureInfo.InvariantCulture));
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Description");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Description");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Income");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Income");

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

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Payment");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Payment");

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

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Sign");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 6);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Sign");

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.BasicProperties(new CellBasicProperties
                        {
                            PdfFont = new GenericFontProvider(TestUtils.GetWingdingFontPath(),
                                TestUtils.GetVerdanaFontPath())
                        });
                    });

                    column.CalculatedField(args =>
                    {
                        var residue = (int?)args.GetValueOf(property: "Residue", nullValue: 0) ?? 0;

                        if (residue > 0)
                        {
                            return "J"; /*:)*/
                        }

                        return "L"; /*:(*/
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Residue");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 7);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Residue");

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

                events.RowStartedInjectCustomRows(customRows =>
                {
                    if (row > 0)
                    {
                        return; //stop adding new rows.
                    }

                    row++;

                    customRows.AddRow(newRow =>
                    {
                        newRow.AddCell(propertyName: "rowNo", propertyValue: 1);
                        newRow.AddCell(propertyName: "Id", propertyValue: 1);

                        newRow.AddCell(propertyName: "Date",
                            DateTime.Parse(s: "3/17/2012", CultureInfo.InvariantCulture));

                        newRow.AddCell(propertyName: "Description", propertyValue: "before 3/17/2012");
                        newRow.AddCell(propertyName: "Income", propertyValue: 100);
                        newRow.AddCell(propertyName: "Payment", propertyValue: 70);
                        newRow.AddCell(propertyName: "Sign", propertyValue: "J");
                        newRow.AddCell(propertyName: "Residue", propertyValue: 30);
                    });
                });
            })
            .Export(export =>
            {
                export.ToExcel();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
    }
}
