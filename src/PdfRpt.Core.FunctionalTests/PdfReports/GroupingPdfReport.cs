using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Headers;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class GroupingPdfReport
{
    [TestMethod]
    public void Verify_GroupingPdfReport_Can_Be_Created()
    {
        var report = CreateGroupingPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateGroupingPdfReport()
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

                header.CustomHeader(new GroupingHeaders
                {
                    PdfRptFont = header.PdfFont
                });
            })
            .MainTableTemplate(template =>
            {
                template.BasicTemplate(BasicTemplate.SilverTemplate);
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);

                table.GroupsPreferences(new GroupsPreferences
                {
                    RepeatGroupHeaderRowPerPage = true,
                    GroupType = GroupType.HideGroupingColumns,
                    RepeatHeaderRowPerGroup = true,
                    ShowOneGroupPerPage = false,
                    SpacingBeforeAllGroupsSummary = 5f,
                    NewGroupAvailableSpacingThreshold = 150,
                    SpacingAfterAllGroupsSummary = 5f,
                    ShowAllGroupsSummaryRow = false // its default value is true
                });

                table.SpacingAfter(spacing: 4f);
            })
            .MainTableDataSource(dataSource =>
            {
                var listOfRows = new List<Employee>();
                var rnd = new Random();

                for (var i = 0; i < 270; i++)
                {
                    listOfRows.Add(new Employee
                    {
                        Age = rnd.Next(minValue: 30, maxValue: 32),
                        Id = i + 1000,
                        Salary = rnd.Next(minValue: 1000, maxValue: 4000),
                        Name = string.Create(CultureInfo.InvariantCulture, $"Employee {i}"),
                        Department = string.Create(CultureInfo.InvariantCulture,
                            $"Department {rnd.Next(minValue: 1, maxValue: 3)}")
                    });
                }

                listOfRows = [.. listOfRows.OrderBy(x => x.Department).ThenBy(x => x.Age)];
                dataSource.StronglyTypedList(listOfRows);
            })
            .MainTableSummarySettings(summarySettings =>
            {
                summarySettings.PreviousPageSummarySettings(label: "Cont.");
                summarySettings.OverallSummarySettings(label: "Sum");
                summarySettings.AllGroupsSummarySettings(label: "Groups Sum");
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
                    column.Width(value: 20);
                    column.HeaderCell(caption: "#");
                    column.AddHeadingCell(caption: "", mergeHeaderCell: false); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Employee>(x => x.Department);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 1);
                    column.Width(value: 20);
                    column.HeaderCell(caption: "Department");

                    column.Group((val1, val2) =>
                    {
                        return string.Equals(Invariant($"{val1}"), Invariant($"{val2}"), StringComparison.Ordinal);
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Employee>(x => x.Age);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 2);
                    column.Width(value: 20);
                    column.HeaderCell(caption: "Age");

                    column.Group((val1, val2) =>
                    {
                        return (int?)val1 == (int?)val2;
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Employee>(x => x.Id);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 20);
                    column.HeaderCell(caption: "Id");
                    column.AddHeadingCell(caption: "", mergeHeaderCell: false); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Employee>(x => x.Name);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.Width(value: 20);
                    column.HeaderCell(caption: "Name");
                    column.AddHeadingCell(caption: "", mergeHeaderCell: false); //------- Extra Header Row - 2
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Employee>(x => x.Salary);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                    column.Width(value: 20);
                    column.HeaderCell(caption: "Salary");
                    column.AddHeadingCell(caption: "", mergeHeaderCell: false); //------- Extra Header Row - 2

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

                events.GroupAdded(args =>
                {
                    //args.PdfDoc.Add(new Phrase("\nGroup added event."));

                    /*var data = args.ColumnCellsSummaryData
                            .Where(data => data.CellData.PropertyName.Equals("propertyName")
                                   && data.GroupNumber == 1);*/

                    var salary = args.LastOverallAggregateValueOf<Employee>(x => x.Salary);

                    var table = new PdfGrid(numColumns: 1)
                    {
                        RunDirection = (int)PdfRunDirection.LeftToRight,
                        WidthPercentage = args.PageSetup?.MainTablePreferences.WidthPercentage ?? 80f
                    };

                    var text = $"Group added event. Total Salary: {salary}";

                    table.AddCell(new PdfPCell(new Phrase(text, args.PdfFont?.Fonts[index: 1]))
                    {
                        Border = 0
                    });

                    table.SpacingBefore = args.PageSetup?.MainTablePreferences.SpacingBefore ?? 0;

                    args.PdfDoc.Add(table);
                });
            })
            .Export(export =>
            {
                export.ToExcel();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
