using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.CustomDataSources;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class DuplicateColumnsPdfReport
{
    [TestMethod]
    public void Verify_DuplicateColumnsPdfReport_Can_Be_Created()
    {
        var report = CreateDuplicateColumnsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateDuplicateColumnsPdfReport()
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
                template.BasicTemplate(BasicTemplate.ClassicTemplate);
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);

                table.GroupsPreferences(new GroupsPreferences
                {
                    GroupType = GroupType.IncludeGroupingColumns,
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
                                                     tblParents.Name,
                                                     tblKids.Name
                                                     from tblParents
                                                         left outer join tblKids
                                                              on tblKids.ParentId = tblParents.Id
                                                     order by
                                                         tblParents.Name,
                                                         tblKids.Name
                         """));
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
                    column.Width(value: 0.5f);
                    column.HeaderCell(caption: "#");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Name", index: 0); // using 2 equal column names
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 1);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Parent Name");

                    column.Group((val1, val2) =>
                    {
                        return string.Equals(Invariant($"{val1}"), Invariant($"{val2}"), StringComparison.Ordinal);
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "Name", index: 1); // using 2 equal column names
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.Order(value: 2);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Child Name");
                    column.IsVisible(visible: true);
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
