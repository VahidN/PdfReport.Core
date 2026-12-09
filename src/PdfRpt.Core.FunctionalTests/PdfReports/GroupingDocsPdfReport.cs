using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.FunctionalTests.Templates;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class GroupingDocsPdfReport
{
    [TestMethod]
    public void Verify_GroupingDocsPdfReport_Can_Be_Created()
    {
        var report = CreateGroupingDocsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    private static GenericFontProvider getWatermarkFont()
        => new(TestUtils.GetVerdanaFontPath(), TestUtils.GetTahomaFontPath())
        {
            Color = new GrayColor(floatGray: 0.75f),
            Size = 50
        };

    public IPdfReportData CreateGroupingDocsPdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.RightToLeft);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A4);

                doc.DocumentMetadata(new DocumentMetadata
                {
                    Author = "Vahid",
                    Application = "نرم افزار ",
                    Keywords = "حساب تفصیلی ",
                    Subject = "حساب تفصیلی ",
                    Title = "حساب تفصیلی "
                });

                doc.DiagonalWatermark(new DiagonalWatermark
                {
                    Text = "Diagonal Watermark\nLine 2\nLine 3",
                    RunDirection = PdfRunDirection.LeftToRight,
                    Font = getWatermarkFont(),
                    FillOpacity = 0.6f,
                    StrokeOpacity = 1
                });

                doc.Compression(new CompressionSettings
                {
                    EnableCompression = true,
                    EnableFullCompression = true
                });
            })
            .DefaultFonts(fonts =>
            {
                fonts.Path(Path.Combine(TestUtils.GetBaseDir(), path2: "fonts", path3: "irsans.ttf"),
                    TestUtils.GetVerdanaFontPath());

                fonts.Size(value: 8);
            })
            .PagesFooter(footer =>
            {
                footer.DefaultFooter(
                    $"کاربر : وحيد | تاریخ تهیه گزارش : {DateTime.Now.ToPersianDateTime(dateSeparator: "/", includeHourMinute: true).FixWeakCharacters()}");
            })
            .PagesHeader(header =>
            {
                header.CacheHeader(cache: true); // It's a default setting to improve the performance.

                header.DefaultHeader(defaultHeader =>
                {
                    defaultHeader.Message(value: "دفتر فرضي");
                    defaultHeader.ImagePath(TestUtils.GetImagePath(fileName: "01.png"));
                });
            })
            .MainTableTemplate(template =>
            {
                template.CustomTemplate(new GrayTemplate());
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);

                table.GroupsPreferences(new GroupsPreferences
                {
                    GroupType = GroupType.HideGroupingColumns,
                    RepeatHeaderRowPerGroup = true,
                    ShowOneGroupPerPage = true,
                    SpacingBeforeAllGroupsSummary = 5f,
                    NewGroupAvailableSpacingThreshold = 5f
                });
            })
            .MainTableDataSource(dataSource =>
            {
                var rows = new List<VoucherRowPrintViewModel>();
                var rnd = new Random();

                for (var i = 0; i < 10; i++)
                {
                    rows.Add(new VoucherRowPrintViewModel
                    {
                        Title = string.Create(CultureInfo.InvariantCulture, $"عنوان {i}"),
                        VoucherNumber = i,
                        VoucherDate = DateTime.Now.AddDays(-i),
                        Description = string.Create(CultureInfo.InvariantCulture, $"توضيحات {i}"),
                        Debtor = i % 2 == 0 ? 0 : rnd.Next(minValue: 1, maxValue: 100),
                        Creditor = i % 2 != 0 ? 0 : rnd.Next(minValue: 1, maxValue: 100)
                    });
                }

                dataSource.StronglyTypedList(rows);
            })
            .MainTableColumns(columns =>
            {
                columns.AddColumn(column =>
                {
                    column.PropertyName<VoucherRowPrintViewModel>(x => x.Title);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.IsRowNumber(rowNumber: true);
                    column.Order(value: 0);
                    column.Width(value: 0.7f);

                    column.Group(includeInGrouping: true, (val1, val2) =>
                    {
                        return string.Equals(Invariant($"{val1}"), Invariant($"{val2}"), StringComparison.Ordinal);
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "rowNumber");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.IsRowNumber(rowNumber: true);
                    column.Order(value: 0);
                    column.Width(value: 0.7f);
                    column.HeaderCell(caption: "ردیف");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<VoucherRowPrintViewModel>(x => x.VoucherNumber);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 0);
                    column.Width(value: 1);
                    column.HeaderCell(caption: "سند");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<VoucherRowPrintViewModel>(x => x.VoucherDate);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);
                    column.Width(value: 1.5f);

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.DisplayFormatFormula(obj =>
                        {
                            if (obj is null || string.IsNullOrEmpty(Invariant($"{obj}")))
                            {
                                return "";
                            }

                            return ((DateTime)obj).ToPersianDateTime();
                        });
                    });

                    column.HeaderCell(caption: "تاریخ");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<VoucherRowPrintViewModel>(x => x.Description);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Left);
                    column.IsVisible(visible: true);
                    column.Order(value: 0);
                    column.Width(value: 4);
                    column.HeaderCell(caption: "شرح");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<VoucherRowPrintViewModel>(x => x.Debtor);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Right);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 1.5f);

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

                    column.HeaderCell(caption: "بدهکار");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<VoucherRowPrintViewModel>(x => x.Creditor);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Right);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 1.5f);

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

                    column.HeaderCell(caption: "بستانکار");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<VoucherRowPrintViewModel>(x => x.CalculatedDetection);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Left);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.Width(value: 1);
                    column.HeaderCell(caption: "تشخیص");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<VoucherRowPrintViewModel>(x => x.CalculatedRemains);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Right);
                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                    column.Width(value: 1.5f);

                    column.ColumnItemsTemplate(template =>
                    {
                        template.TextBlock();

                        template.DisplayFormatFormula(obj => obj is null || string.IsNullOrEmpty(Invariant($"{obj}"))
                            ? ""
                            : string.Format(CultureInfo.InvariantCulture, format: "{0:n0}", obj));
                    });

                    column.HeaderCell(caption: "مانده");
                });
            })
            .MainTableSummarySettings(summarySettings =>
            {
                summarySettings.OverallSummarySettings(label: "جمع کل");
                summarySettings.PreviousPageSummarySettings(label: "نقل از صفحه قبل");

                //summarySettings.AllGroupsSummarySettings("جمع نهايي");
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "داده ای جهت نمایش وجود ندارد.");

                events.CellCreated(args =>
                {
                    args.Cell?.BasicProperties?.CellPadding = 4f;
                });

                events.MainTableAdded(args =>
                {
                    var taxTable = new PdfGrid(numColumns: 3); // Create a clone of the MainTable's structure
                    taxTable.RunDirection = 3;

                    taxTable.SetWidths(new float[]
                    {
                        3,
                        3,
                        3
                    });

                    taxTable.WidthPercentage = 100f;
                    taxTable.SpacingBefore = 10f;

                    taxTable.AddSimpleRow((data, cellProperties) =>
                    {
                        data.Value = "امضاء تنظیم کننده";
                        cellProperties.ShowBorder = true;
                        cellProperties.PdfFont = args.PdfFont;
                    }, (data, cellProperties) =>
                    {
                        data.Value = "امضاء حسابدار";
                        cellProperties.ShowBorder = true;
                        cellProperties.PdfFont = args.PdfFont;
                    }, (data, cellProperties) =>
                    {
                        data.Value = "امضاء مدیرعامل";
                        cellProperties.ShowBorder = true;
                        cellProperties.PdfFont = args.PdfFont;
                    });

                    args.PdfDoc.Add(taxTable);
                });
            })
            .Export(export =>
            {
                export.ToExcel(description: "خروجی اکسل");
                export.ToCsv(description: "خروجی CSV");
                export.ToXml(description: "خروجی XML");
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
