#pragma warning disable CA1814
using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.CustomDataSources;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class BiDimensionalArrayPdfReport
{
    [TestMethod]
    public void Verify_BiDimensionalArrayPdfReport_Can_Be_Created()
    {
        var table = new string[3, 3]
        {
            {
                "a",
                "b",
                "c"
            },
            {
                "d",
                "e",
                "f"
            },
            {
                "g",
                "h",
                "i"
            }
        };

        var report = CreateBiDimensionalArrayPdfReport(table);

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateBiDimensionalArrayPdfReport(string[,] inputTable)
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.LeftToRight);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A4);

                doc.DocumentMetadata(new DocumentMetadata
                {
                    Author = "Vahid",
                    Application = "PdfRpt",
                    Keywords = "2d-array Rpt.",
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
            })
            .MainTableDataSource(dataSource =>
            {
                dataSource.CustomDataSource(() => new BiDimensionalArrayDataSource(inputTable));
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

                for (var j = 0; j < inputTable.GetLength(dimension: 1); j++)
                {
                    columns.AddColumn(column =>
                    {
                        column.PropertyName(string.Create(CultureInfo.InvariantCulture, $"Col{j}"));
                        column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                        column.IsVisible(visible: true);
                        column.Order(j);
                        column.Width(value: 2);
                        column.HeaderCell(string.Create(CultureInfo.InvariantCulture, $"Col{j}"));
                    });
                }
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Export(export =>
            {
                export.ToExcel();
                export.ToCsv();
                export.ToXml();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
#pragma warning restore CA1814
