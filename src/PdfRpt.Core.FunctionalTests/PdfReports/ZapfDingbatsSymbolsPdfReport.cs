using System.Drawing;
using System.Dynamic;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class ZapfDingbatsSymbolsPdfReport
{
    [TestMethod]
    public void Verify_ZapfDingbatsSymbolsPdfReport_Can_Be_Created()
    {
        var report = CreateZapfDingbatsSymbolsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateZapfDingbatsSymbolsPdfReport()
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
                    defaultHeader.Message(value: "Adobe Zapf Dingbats Symbols");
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
                var items = new List<ExpandoObject>();

                foreach (var item in Enum.GetNames<AdobeZapfDingbats>())
                {
                    var value = Enum.Parse<AdobeZapfDingbats>(item);

                    dynamic fontItem = new ExpandoObject();
                    fontItem.AdobeZapfDingbats = item;

                    fontItem.Value = string.Format(CultureInfo.InvariantCulture, format: "{0}/0x{1:X2}", (int)value,
                        (int)value);

                    fontItem.Symbol = value;

                    items.Add(fontItem);
                }

                dataSource.DynamicData(items);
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
                    column.PropertyName(name: "AdobeZapfDingbats");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 4);
                    column.HeaderCell(caption: "Adobe Zapf Dingbats");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Value");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 1);
                    column.HeaderCell(caption: "Value");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Symbol");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 1);
                    column.HeaderCell(caption: "Symbol");

                    column.ColumnItemsTemplate(template =>
                    {
                        template.Symbol(list =>
                        {
                            var data = list.GetValueOf(property: "Symbol");

                            if (data is not null && Enum.IsDefined(typeof(AdobeZapfDingbats), data))
                            {
                                return (AdobeZapfDingbats)data;
                            }

                            return AdobeZapfDingbats.BallotX;
                        });
                    });
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
