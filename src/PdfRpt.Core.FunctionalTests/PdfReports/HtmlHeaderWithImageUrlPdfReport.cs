using System.Drawing;
using System.Net.NetworkInformation;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class HtmlHeaderWithImageUrlPdfReport
{
    [TestMethod]
    public void Verify_HtmlHeaderWithImageUrlPdfReport_Can_Be_Created()
    {
        var report = CreateHtmlHeaderWithImageUrlPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateHtmlHeaderWithImageUrlPdfReport()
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

                doc.DocumentMargins(new DocumentMargins
                {
                    Bottom = 50,
                    Left = 36,
                    Right = 36,
                    Top = 36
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
                footer.HtmlFooter(rptFooter =>
                {
                    rptFooter.PageFooterProperties(new FooterBasicProperties
                    {
                        RunDirection = PdfRunDirection.LeftToRight,
                        ShowBorder = true,
                        PdfFont = footer.PdfFont,
                        TotalPagesCountTemplateHeight = 10,
                        TotalPagesCountTemplateWidth = 50
                    });

                    rptFooter.AddPageFooter(pageFooter =>
                    {
                        // TotalPagesNumber is a custom image.
                        var page = string.Create(CultureInfo.InvariantCulture,
                            $"Page {pageFooter.CurrentPageNumber} Of <img src='TotalPagesNumber' />");

                        var date = DateTime.Now.ToString(format: "MM/dd/yyyy", CultureInfo.InvariantCulture);

                        return string.Format(CultureInfo.InvariantCulture, format: """
                            <table style='font-size:9pt;font-family:tahoma;'>
                            						  								<tr>
                                														<td align='center' bgcolor='#00FF00' colspan='2'>Hello</td>
                             													    </tr>
                            														<tr>
                            															<td width='50%' align='left'>{0}</td>
                            															<td width='50%' align='right'>{1}</td>
                            														 </tr>
                            												</table>
                            """, page, date);
                    });
                });
            })
            .PagesHeader(header =>
            {
                header.HtmlHeader(rptHeader =>
                {
                    rptHeader.PageHeaderProperties(new HeaderBasicProperties
                    {
                        RunDirection = PdfRunDirection.LeftToRight,
                        ShowBorder = true,
                        PdfFont = header.PdfFont
                    });

                    rptHeader.AddPageHeader(_ =>
                    {
                        const string message = "Grouping employees by department and age.";
                        var photo = TestUtils.GetImagePath(fileName: "01.png");

                        var imageUrl = NetworkInterface.GetIsNetworkAvailable()
                            ? "<img src='https://raw.githubusercontent.com/VahidN/PdfReport.Core/master/src/PdfRpt.Core.FunctionalTests/Images/01.png' />"
                            : $"<img src='{photo}' />";

                        return string.Format(CultureInfo.InvariantCulture, format: """
                            <table style='width: 100%;font-size:9pt;font-family:tahoma;'>
                            													<tr>
                            														<td align='center'>{0}</td>
                            													</tr>
                            													<tr>
                            														<td align='center'>{1}</td>
                            													</tr>
                            												</table>
                            """, imageUrl, message);
                    });

                    rptHeader.GroupHeaderProperties(new HeaderBasicProperties
                    {
                        RunDirection = PdfRunDirection.LeftToRight,
                        ShowBorder = true,
                        SpacingBeforeTable = 10f,
                        PdfFont = header.PdfFont
                    });

                    rptHeader.AddGroupHeader(groupHeader =>
                    {
                        var data = groupHeader.NewGroupInfo;
                        var groupName = data.GetSafeStringValueOf<Employee>(x => x.Department);
                        var age = data.GetSafeStringValueOf<Employee>(x => x.Age);

                        return string.Format(CultureInfo.InvariantCulture, format: """
                            <table style='width: 100%; font-size:9pt;font-family:tahoma;'>
                            															<tr>
                            																<td style='width:25%;border-bottom-width:0.2; border-bottom-color:red;border-bottom-style:solid'>Department:</td>
                            																<td style='width:75%'>{0}</td>
                            															</tr>
                            															<tr>
                            																<td style='width:25%'>Age:</td>
                            																<td style='width:75%'>{1}</td>
                            															</tr>
                            												</table>
                            """, groupName, age);
                    });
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
                    GroupType = GroupType.HideGroupingColumns,
                    RepeatHeaderRowPerGroup = true,
                    ShowOneGroupPerPage = false,
                    SpacingBeforeAllGroupsSummary = 5f,
                    NewGroupAvailableSpacingThreshold = 150
                });
            })
            .MainTableDataSource(dataSource =>
            {
                var listOfRows = new List<Employee>();
                var rnd = new Random();

                for (var i = 0; i < 170; i++)
                {
                    listOfRows.Add(new Employee
                    {
                        Age = rnd.Next(minValue: 25, maxValue: 35),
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
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Employee>(x => x.Name);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.Width(value: 20);
                    column.HeaderCell(caption: "Name");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<Employee>(x => x.Salary);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 5);
                    column.Width(value: 20);
                    column.HeaderCell(caption: "Salary");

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
            })
            .Export(export =>
            {
                export.ToExcel();
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
