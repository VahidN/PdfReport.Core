using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.CustomDataSources;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class DbImagePdfReport
{
    [TestMethod]
    public void Verify_DbImagePdfReport_Can_Be_Created()
    {
        var report = CreateDbImagePdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateDbImagePdfReport()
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
                template.BasicTemplate(BasicTemplate.AutumnTemplate);
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.FitToContent);
            })
            .MainTableDataSource(dataSource =>
            {
                dataSource.CustomDataSource(() => new SqliteDataReaderDataSource(
                    $"Data Source={Path.Combine(TestUtils.GetBaseDir(), path2: "data", path3: "blogs.sqlite")}",
                    sql: """
                         SELECT [url], [name], [NumberOfPosts], [AddDate], [thumbnail]
                                                        FROM [tblBlogs]
                                                        WHERE [NumberOfPosts]>=@p1
                         """, 10));
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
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
                    column.HeaderCell(caption: "#");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "url");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.HeaderCell(caption: "Url");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "name");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.HeaderCell(caption: "Name");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "NumberOfPosts");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.HeaderCell(caption: "Posts");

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
                    column.PropertyName(name: "AddDate");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.HeaderCell(caption: "Add Date");

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.DisplayFormatFormula(obj => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                            ? ""
                            : DateTime.Parse(Invariant($"{obj}"), CultureInfo.InvariantCulture)
                                .ToString(format: "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture));
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "thumbnail");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                    column.HeaderCell(caption: "Thumbnail");
                    column.ColumnItemsTemplate(t => t.ByteArrayImage(defaultImageFilePath: "", fitImages: false));
                });
            })
            .Export(export =>
            {
                export.ToXml();
                export.ToExcel();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
