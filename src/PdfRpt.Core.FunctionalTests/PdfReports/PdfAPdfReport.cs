using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.CustomDataSources;
using PdfRpt.Core.FunctionalTests.Templates;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

// PDF/A:
// Encryption is not allowed.
// Embedded files are not allowed.
// All fonts must be embedded.
// Transparent images are forbidden.
[TestClass]
public class PdfAPdfReport
{
    [TestMethod]
    public void Verify_PdfAPdfReport_Can_Be_Created()
    {
        var report = CreatePdfAPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreatePdfAPdfReport()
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

                doc.ConformanceLevel(PdfXConformance.PDFX32002);
            })
            .DefaultFonts(fonts =>
            {
                fonts.Path(TestUtils.GetVerdanaFontPath(), TestUtils.GetTahomaFontPath());
                fonts.Size(value: 9);
                fonts.Color(Color.Black);
            })
            .PagesHeader(header =>
            {
                header.CacheHeader(cache: true); // It's a default setting to improve the performance.

                header.DefaultHeader(h =>
                {
                    h.Message(value: "Our new Rpt");
                    h.ImagePath(TestUtils.GetImagePath(fileName: "05.png"));
                });
            })
            .PagesFooter(footer =>
            {
                footer.DefaultFooter(DateTime.Now.ToString(format: "MM/dd/yyyy", CultureInfo.InvariantCulture));
            })
            .MainTableTemplate(t => t.CustomTemplate(new TransparentTemplate()))
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.FitToContent);
            })
            .MainTableDataSource(dataSource =>
            {
                dataSource.Crosstab(TransactionsDataSource.PivotTransactionsList());
            })
            .MainTableSummarySettings(summarySettings =>
            {
                summarySettings.OverallSummarySettings(label: "Grand Total");
                summarySettings.PreviousPageSummarySettings(label: "PerviousPage Summary");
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
                    column.HeaderCell(caption: "#"); //------- Main Header Row
                    column.AddHeadingCell(caption: ""); //------- Extra Header Row - 1
                });

                addColumn(columns, propertyName: "SalesPerson", caption: "Sales Person",
                    headingCaption: "", mergeHeaderCell: false, order: 1,
                    showTotal: false);

                addColumn(columns, propertyName: "Corolla SalePrice", caption: "SalePrice",
                    headingCaption: "Corolla", mergeHeaderCell: true, order: 2);

                addColumn(columns, propertyName: "Corolla Count", caption: "Count",
                    headingCaption: "", mergeHeaderCell: false, order: 3);

                addColumn(columns, propertyName: "Camry SalePrice", caption: "SalePrice",
                    headingCaption: "Camry", mergeHeaderCell: true, order: 4);

                addColumn(columns, propertyName: "Camry Count", caption: "Count",
                    headingCaption: "", mergeHeaderCell: false, order: 5);

                addColumn(columns, propertyName: "Prius SalePrice", caption: "SalePrice",
                    headingCaption: "Prius", mergeHeaderCell: true, order: 6);

                addColumn(columns, propertyName: "Prius Count", caption: "Count",
                    headingCaption: "", mergeHeaderCell: false, order: 7);

                addColumn(columns, propertyName: "SalePrice", caption: "SalePrice",
                    headingCaption: "Total", mergeHeaderCell: true, order: 8);

                addColumn(columns, propertyName: "Count", caption: "Count",
                    headingCaption: "", mergeHeaderCell: false, order: 9);
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));

    private static void addColumn(MainTableColumnsBuilder columns, string propertyName, string caption,
        string headingCaption, bool mergeHeaderCell, int order,
        bool showTotal = true)
        => columns.AddColumn(column =>
        {
            column.PropertyName(propertyName);
            column.CellsHorizontalAlignment(HorizontalAlignment.Center);
            column.IsVisible(visible: true);
            column.Order(order);
            column.HeaderCell(caption); //------- Main Header Row
            column.AddHeadingCell(headingCaption, mergeHeaderCell); //------- Extra Header Row

            if (showTotal)
            {
                column.AggregateFunction(aggregateFunction =>
                {
                    aggregateFunction.NumericAggregateFunction(AggregateFunction.Sum);

                    aggregateFunction.DisplayFormatFormula(obj
                        => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                            ? ""
                            : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj));
                });
            }

            column.ColumnItemsTemplate(template =>
            {
                template.TextBlock();

                template.DisplayFormatFormula(obj => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                    ? ""
                    : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj));
            });
        });
}
