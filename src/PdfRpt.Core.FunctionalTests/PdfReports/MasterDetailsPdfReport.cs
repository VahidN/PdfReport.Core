using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.CustomDataSources;
using PdfRpt.Core.FunctionalTests.Headers;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class MasterDetailsPdfReport
{
    [TestMethod]
    public void Verify_MasterDetailsPdfReport_Can_Be_Created()
    {
        var report = CreateMasterDetailsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateMasterDetailsPdfReport()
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
            .PagesHeader(header =>
            {
                header.CacheHeader(cache: true); // It's a default setting to improve the performance.

                header.CustomHeader(new MasterDetailsHeaders
                {
                    PdfRptFont = header.PdfFont
                });
            })
            .PagesFooter(footer =>
            {
                footer.DefaultFooter(DateTime.Now.ToString(format: "MM/dd/yyyy", CultureInfo.InvariantCulture));
            })
            .MainTableTemplate(t => t.BasicTemplate(BasicTemplate.SilverTemplate))
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);

                table.GroupsPreferences(new GroupsPreferences
                {
                    GroupType = GroupType.HideGroupingColumns,
                    RepeatHeaderRowPerGroup = true,
                    ShowOneGroupPerPage = false,
                    SpacingBeforeAllGroupsSummary = 5f,
                    NewGroupAvailableSpacingThreshold = 170
                });
            })
            .MainTableDataSource(dataSource =>
            {
                dataSource.CustomDataSource(() => new SqliteDataReaderDataSource(
                    $"Data Source={Path.Combine(TestUtils.GetBaseDir(), path2: "data", path3: "blogs.sqlite")}",
                    sql: """
                         select
                                                     tblParents.BirthDate as ParentBirthDate,
                                                     tblParents.Name as ParentName,
                                                     tblParents.LastName as ParentLastName,
                                                     tblKids.Name as KidName,
                                                     tblKids.BirthDate as KidBirthDate
                                                     from tblParents
                                                         left outer join tblKids
                                                              on tblKids.ParentId = tblParents.Id
                                                     order by
                                                         tblParents.Name,
                                                         tblParents.LastName,
                                                         tblKids.Name
                         """));
            })
            .MainTableColumns(columns =>
            {
                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "rowNo");
                    column.IsRowNumber(rowNumber: true);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Left);
                    column.IsVisible(visible: true);
                    column.Order(value: 0);
                    column.Width(value: 1);
                    column.HeaderCell(caption: "#");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "ParentBirthDate");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 1);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "ParentBirthDate");

                    column.Group((val1, val2) =>
                    {
                        var date1 = DateTime.Parse(Invariant($"{val1}"), CultureInfo.InvariantCulture);
                        var date2 = DateTime.Parse(Invariant($"{val2}"), CultureInfo.InvariantCulture);

                        return date1.Year == date2.Year && date1.Month == date2.Month && date1.Day == date2.Day;
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "ParentName");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 2);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "ParentName");

                    column.Group((val1, val2) =>
                    {
                        return string.Equals(Invariant($"{val1}"), Invariant($"{val2}"), StringComparison.Ordinal);
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "ParentLastName");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 3);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "ParentLastName");

                    column.Group((val1, val2) =>
                    {
                        return string.Equals(Invariant($"{val1}"), Invariant($"{val2}"), StringComparison.Ordinal);
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "KidName");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 4);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Child Name");
                    column.IsVisible(visible: true);
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "KidBirthDate");
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 5);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "BirthDate");
                    column.IsVisible(visible: true);
                });
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .Export(e => e.ToExcel())
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
