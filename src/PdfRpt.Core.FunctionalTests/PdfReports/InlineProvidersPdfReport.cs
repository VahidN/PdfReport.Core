using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class InlineProvidersPdfReport
{
    [TestMethod]
    public void Verify_InlineProvidersPdfReport_Can_Be_Created()
    {
        var report = CreateInlineProvidersPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateInlineProvidersPdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.LeftToRight);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A4);

                doc.DocumentMetadata(new DocumentMetadata
                {
                    Author = "Vahid",
                    Application = "PdfRpt",
                    Keywords = "IList Rpt.",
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
                var date = DateTime.Now.ToString(format: "MM/dd/yyyy", CultureInfo.InvariantCulture);

                footer.InlineFooter(inlineFooter =>
                {
                    inlineFooter.FooterProperties(new FooterBasicProperties
                    {
                        PdfFont = footer.PdfFont,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        RunDirection = PdfRunDirection.LeftToRight,
                        SpacingBeforeTable = 30,
                        TotalPagesCountTemplateHeight = 9,
                        TotalPagesCountTemplateWidth = 50
                    });

                    inlineFooter.AddPageFooter(data =>
                    {
                        return createFooter(footer, date, data);
                    });
                });
            })
            .PagesHeader(header =>
            {
                header.CacheHeader(cache: true); // It's a default setting to improve the performance.

                header.InlineHeader(inlineHeader =>
                {
                    inlineHeader.AddPageHeader(_ =>
                    {
                        return createHeader(header);
                    });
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
                var listOfRows = new List<User>();

                for (var i = 0; i < 200; i++)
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

                        template.DisplayFormatFormula(obj => obj is null
                            ? ""
                            : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj));
                    });

                    column.AggregateFunction(aggregateFunction =>
                    {
                        aggregateFunction.NumericAggregateFunction(AggregateFunction.Sum);

                        aggregateFunction.DisplayFormatFormula(obj
                            => obj is null ? "" : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj));
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<User>(x => x.Id);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Code");

                    column.ColumnItemsTemplate(itemsTemplate =>
                    {
                        itemsTemplate.InlineField(inlineField =>
                        {
                            inlineField.RenderCell(cellData =>
                            {
                                var data = cellData.Attributes?.RowData.TableRowData;
                                var id = data.GetSafeStringValueOf<User>(x => x.Id);

                                var pdfCell = new PdfPCell(new Phrase(id,
                                    cellData.Attributes?.BasicProperties.PdfFont?.Fonts[index: 0]));

                                return pdfCell;
                            });
                        });
                    });
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Export(export =>
            {
                export.ToExcel();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));

    private static PdfGrid createHeader(PagesHeaderBuilder header)
    {
        var table = new PdfGrid(numColumns: 1)
        {
            WidthPercentage = 100,
            RunDirection = PdfWriter.RUN_DIRECTION_LTR,
            SpacingAfter = 7
        };

        var title = header.PdfFont.FontSelector.Process(text: "Our new rpt.");

        var pdfCell = new PdfPCell(title)
        {
            RunDirection = PdfWriter.RUN_DIRECTION_LTR,
            BorderWidthLeft = 0,
            BorderWidthRight = 0,
            BorderWidthTop = 0,
            BorderWidthBottom = 1,
            Padding = 4,
            BorderColorBottom = new BaseColor(Color.LightGray.ToArgb()),
            HorizontalAlignment = Element.ALIGN_CENTER
        };

        table.AddCell(pdfCell);

        return table;
    }

    private static PdfGrid createFooter(PagesFooterBuilder footer, string date, FooterData data)
    {
        var table = new PdfGrid(numColumns: 4)
        {
            WidthPercentage = 100,
            RunDirection = PdfWriter.RUN_DIRECTION_LTR
        };

        var datePhrase = footer.PdfFont.FontSelector.Process(date);

        var datePdfCell = new PdfPCell(datePhrase)
        {
            RunDirection = PdfWriter.RUN_DIRECTION_LTR,
            BorderWidthLeft = 0,
            BorderWidthRight = 0,
            BorderWidthTop = 1,
            BorderWidthBottom = 0,
            Padding = 4,
            BorderColorTop = new BaseColor(Color.LightGray.ToArgb()),
            HorizontalAlignment = Element.ALIGN_CENTER
        };

        var nullPdfCell = new PdfPCell
        {
            RunDirection = PdfWriter.RUN_DIRECTION_LTR,
            BorderWidthLeft = 0,
            BorderWidthRight = 0,
            BorderWidthTop = 1,
            BorderWidthBottom = 0,
            Padding = 4,
            BorderColorTop = new BaseColor(Color.LightGray.ToArgb()),
            HorizontalAlignment = Element.ALIGN_RIGHT
        };

        var pageNumberPhrase =
            footer.PdfFont.FontSelector.Process(string.Create(CultureInfo.InvariantCulture,
                $"Page {data.CurrentPageNumber} of "));

        var pageNumberPdfCell = new PdfPCell(pageNumberPhrase)
        {
            RunDirection = PdfWriter.RUN_DIRECTION_LTR,
            BorderWidthLeft = 0,
            BorderWidthRight = 0,
            BorderWidthTop = 1,
            BorderWidthBottom = 0,
            Padding = 4,
            BorderColorTop = new BaseColor(Color.LightGray.ToArgb()),
            HorizontalAlignment = Element.ALIGN_RIGHT
        };

        var totalPagesNumberImagePdfCell = new PdfPCell(data.TotalPagesCountImage)
        {
            RunDirection = PdfWriter.RUN_DIRECTION_LTR,
            BorderWidthLeft = 0,
            BorderWidthRight = 0,
            BorderWidthTop = 1,
            BorderWidthBottom = 0,
            Padding = 4,
            PaddingLeft = 0,
            BorderColorTop = new BaseColor(Color.LightGray.ToArgb()),
            HorizontalAlignment = Element.ALIGN_LEFT
        };

        table.AddCell(datePdfCell);
        table.AddCell(nullPdfCell);
        table.AddCell(pageNumberPdfCell);
        table.AddCell(totalPagesNumberImagePdfCell);

        return table;
    }
}
