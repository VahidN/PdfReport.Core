using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class StackedPropertiesPdfReport
{
    [TestMethod]
    public void Verify_StackedPropertiesPdfReport_Can_Be_Created()
    {
        var report = CreateStackedPropertiesPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateStackedPropertiesPdfReport()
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
                    defaultHeader.Message(value: "Our new Rpt");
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
                var listOfRows = new List<Shipping>();

                for (var i = 1; i <= 100; i++)
                {
                    listOfRows.Add(new Shipping
                    {
                        Type = string.Create(CultureInfo.InvariantCulture, $"Type {i}"),
                        Number = i,
                        OrderNumber = i + 1000,
                        Name = string.Create(CultureInfo.InvariantCulture, $"Name {i}"),
                        Quantity = i * 2,
                        Weight = i + 50,
                        Destination = string.Create(CultureInfo.InvariantCulture, $"Destination {i}"),
                        ClearanceDate = DateTime.Now.AddDays(i),
                        Description = string.Create(CultureInfo.InvariantCulture, $"Description {i}")
                    });
                }

                dataSource.StronglyTypedList(listOfRows);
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
                    column.HeaderCell(caption: "#"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: false); //------- Extra Header Row - 1
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "col2");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Number"); //------- Main Header Row
                    column.AddHeadingCell(caption: "Type", mergeHeaderCell: false); //------- Extra Header Row - 1

                    column.ColumnItemsTemplate(itemsTemplate =>
                    {
                        itemsTemplate.Html();
                    });

                    column.CalculatedField(list =>
                    {
                        var type = list.GetSafeStringValueOf<Shipping>(x => x.Type);
                        var number = list.GetSafeStringValueOf<Shipping>(x => x.Number);

                        return $"""
                                <table style='width: 100%; font-size:9pt;'>
                                												<tr>
                                													<td align='center'>{type}</td>
                                												</tr>
                                												<tr>
                                													<td align='center'>{number}</td>
                                												</tr>
                                									   </table>

                                """;
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "col3");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Name"); //------- Main Header Row

                    column.AddHeadingCell(caption: "Order Number",
                        mergeHeaderCell: false); //------- Extra Header Row - 1

                    column.ColumnItemsTemplate(itemsTemplate =>
                    {
                        itemsTemplate.Html();
                    });

                    column.CalculatedField(list =>
                    {
                        var name = list.GetSafeStringValueOf<Shipping>(x => x.Name);
                        var orderNumber = list.GetSafeStringValueOf<Shipping>(x => x.OrderNumber);

                        return $"""
                                <table style='width: 100%; font-size:9pt;'>
                                												<tr>
                                													<td align='center'>{orderNumber}</td>
                                												</tr>
                                												<tr>
                                													<td align='center'>{name}</td>
                                												</tr>
                                									   </table>

                                """;
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "col4");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Weight"); //------- Main Header Row
                    column.AddHeadingCell(caption: "Quantity", mergeHeaderCell: false); //------- Extra Header Row - 1

                    column.ColumnItemsTemplate(itemsTemplate =>
                    {
                        itemsTemplate.Html();
                    });

                    column.CalculatedField(list =>
                    {
                        var weight = list.GetSafeStringValueOf<Shipping>(x => x.Weight);
                        var quantity = list.GetSafeStringValueOf<Shipping>(x => x.Quantity);

                        return $"""
                                <table style='width: 100%; font-size:9pt;'>
                                												<tr>
                                													<td align='center'>{quantity}</td>
                                												</tr>
                                												<tr>
                                													<td align='center'>{weight}</td>
                                												</tr>
                                									   </table>

                                """;
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "col5");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Clearance Date"); //------- Main Header Row

                    column.AddHeadingCell(caption: "Destination",
                        mergeHeaderCell: false); //------- Extra Header Row - 1

                    column.ColumnItemsTemplate(itemsTemplate =>
                    {
                        itemsTemplate.Html();
                    });

                    column.CalculatedField(list =>
                    {
                        var clearanceDate = list.GetSafeStringValueOf<Shipping>(x => x.ClearanceDate);
                        var destination = list.GetSafeStringValueOf<Shipping>(x => x.Destination);

                        return $"""
                                <table style='width: 100%; font-size:9pt;'>
                                												<tr>
                                													<td align='center'>{destination}</td>
                                												</tr>
                                												<tr>
                                													<td align='center'>{clearanceDate}</td>
                                												</tr>
                                									   </table>

                                """;
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Shipping>(x => x.Description);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Description"); //------- Main Header Row
                    column.AddHeadingCell(caption: "", mergeHeaderCell: false); //------- Extra Header Row - 1
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
