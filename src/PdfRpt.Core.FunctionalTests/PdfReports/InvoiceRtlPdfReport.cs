using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.FunctionalTests.Templates;
using PdfRpt.Core.Helper;
using Font = iTextSharp.text.Font;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class InvoiceRtlPdfReport
{
    [TestMethod]
    public void Verify_InvoiceRtlPdfReport_Can_Be_Created()
    {
        var reportBytes = CreateInvoiceRtlPdfReport();
        TestUtils.VerifyPdfFileIsReadable(reportBytes);
    }

    private static PdfGrid createHeader()
    {
        var table = new PdfGrid(numColumns: 1)
        {
            WidthPercentage = 100,
            RunDirection = PdfWriter.RUN_DIRECTION_RTL,
            SpacingAfter = 7
        };

        var basefont = BaseFont.CreateFont(TestUtils.GetTahomaFontPath(), BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

        var gillsans = new Font(basefont, size: 30, Font.BOLD,
            new BaseColor(ColorTranslator.FromHtml(htmlColor: "#009cde").ToArgb()));

        var selector = new FontSelector();
        selector.AddFont(gillsans);
        var title = selector.Process(text: "PayPing");

        var pdfCell = new PdfPCell(title)
        {
            RunDirection = PdfWriter.RUN_DIRECTION_RTL,
            BorderWidthLeft = 0,
            BorderWidthRight = 0,
            BorderWidthTop = 0,
            BorderWidthBottom = 1,
            PaddingBottom = 10,
            BorderColorBottom = new BaseColor(Color.LightGray.ToArgb()),
            HorizontalAlignment = Element.ALIGN_CENTER
        };

        table.AddCell(pdfCell);

        return table;
    }

    private static List<InvoicePdfViewModel> getDataSourceList()
    {
        var dataSourceList = new List<InvoicePdfViewModel>
        {
            new()
            {
                Status = "پرداخت کننده",
                Details = "sdfsddssdf"
            },
            new()
            {
                Status = "توضیح پرداخت",
                Details = "thhtrhrh"
            },
            new()
            {
                Status = "دریافت کننده(فروشنده)",
                Details = "name"
            },
            new()
            {
                Status = "کد خرید",
                Details = "payment.Code"
            },
            new()
            {
                Status = "تاریخ پرداخت",
                Details = "hjghjgh"
            },
            new()
            {
                Status = "شماره پرداخت",
                Details = "kukuuuuuuuuuuuuu"
            },
            new()
            {
                Status = "مبلغ",
                Details = string.Create(CultureInfo.InvariantCulture, $"{2545450:#,0} تومان").ToPersianNumbers()
            }
        };

        return dataSourceList;
    }

    public byte[] CreateInvoiceRtlPdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.RightToLeft);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A5);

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

                doc.PrintingPreferences(new PrintingPreferences
                {
                    ShowPrintDialogAutomatically = false
                });
            })
            .DefaultFonts(fonts =>
            {
                fonts.Path(Path.Combine(TestUtils.GetBaseDir(), path2: "fonts", path3: "irsans.ttf"),
                    TestUtils.GetVerdanaFontPath());

                fonts.Size(value: 9);
                fonts.Color(Color.Black);
            })
            .PagesFooter(footer =>
            {
                footer.DefaultFooter(
                    $"تاريخ: {DateTime.Now.ToPersianDateTime(dateSeparator: "/", includeHourMinute: true).FixWeakCharacters()}",
                    PdfRunDirection.RightToLeft);
            })
            .PagesHeader(header =>
            {
                header.CacheHeader(cache: true);

                header.InlineHeader(inlineHeader =>
                {
                    inlineHeader.AddPageHeader(_ => createHeader());
                });
            })
            .MainTableTemplate(template =>
            {
                template.CustomTemplate(new TransparentTemplate());
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);
                table.SpacingAfter(spacing: 0);
            })
            .MainTableDataSource(dataSource =>
            {
                dataSource.StronglyTypedList(getDataSourceList());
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
                    column.FixedHeight(value: 30);
                    column.HeaderCell(caption: "#");
                    column.AddHeadingCell(caption: "فاکتور پرداخت", mergeHeaderCell: true);
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<InvoicePdfViewModel>(x => x.Status);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Left);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 6);
                    column.MinimumHeight(value: 30);
                    column.HeaderCell(caption: "اطلاعات");
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true);
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<InvoicePdfViewModel>(x => x.Details);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 5);
                    column.HeaderCell(caption: "جزئیات");
                    column.AddHeadingCell(caption: "", mergeHeaderCell: true);
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "رکوردی یافت نشد.");

                events.MainTableAdded(args =>
                {
                    var infoTable = new PdfGrid(numColumns: 1)
                    {
                        WidthPercentage = 100
                    };

                    infoTable.AddSimpleRow((cellData, properties) =>
                    {
                        cellData.Value = "این فاکتور به منزله پرداخت شما به اشکان است.";
                        properties.PdfFont = events.PdfFont;
                        properties.FontColor = BaseColor.Gray;
                        properties.RunDirection = PdfRunDirection.RightToLeft;
                    });

                    infoTable.AddSimpleRow((cellData, properties) =>
                    {
                        cellData.Value = "هر گونه سوال در مورد خدمات یا محصول را با فروشنده در میان گذارید";
                        properties.PdfFont = events.PdfFont;
                        properties.FontColor = BaseColor.Gray;
                        properties.RunDirection = PdfRunDirection.RightToLeft;
                    });

                    args.PdfDoc.Add(infoTable.AddBorderToTable(BaseColor.LightGray, spacingBefore: 1f));
                });
            })
            .Export(export =>
            {
                export.ToExcel();
            })
            .GenerateAsByteArray();
}
