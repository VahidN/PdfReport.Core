using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class EnumsPdfReport
{
    [TestMethod]
    public void Verify_EnumsPdfReport_Can_Be_Created()
    {
        var report = CreateEnumsPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateEnumsPdfReport()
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

                doc.PrintingPreferences(new PrintingPreferences
                {
                    ShowPrintDialogAutomatically = false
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
                table.NumberOfDataRowsPerPage(rowsPerPage: 5);
            })
            .MainTableDataSource(dataSource =>
            {
                var listOfRows = new List<PersonnelReadModel>
                {
                    new()
                    {
                        DisplayName = "User 1",
                        Status = UserStaus.Active,
                        Roles = PersonnelRoles.Driver
                    },
                    new()
                    {
                        DisplayName = "User 2",
                        Status = UserStaus.Active,
                        Roles = PersonnelRoles.Driver | PersonnelRoles.Employee
                    },
                    new()
                    {
                        DisplayName = "User 3",
                        Status = UserStaus.Active,
                        Roles = PersonnelRoles.Driver | PersonnelRoles.Employee | PersonnelRoles.Guard
                    },
                    new()
                    {
                        DisplayName = "User 4",
                        Status = null,
                        Roles = null
                    },
                    new()
                    {
                        DisplayName = "User 5",
                        Status = UserStaus.Active,
                        Roles = PersonnelRoles.None
                    }
                };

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
                    column.PropertyName<PersonnelReadModel>(x => x.DisplayName);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 2);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Name", horizontalAlignment: HorizontalAlignment.Center);

                    column.Font(font =>
                    {
                        font.Size(value: 10);
                        font.Color(Color.Brown);
                    });
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<PersonnelReadModel>(x => x.Status);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 3);
                    column.Width(value: 3);
                    column.HeaderCell(caption: "Status");
                    column.PaddingLeft(value: 25);
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<PersonnelReadModel>(x => x.Roles);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 4);
                    column.Width(value: 2);
                    column.HeaderCell(caption: "Roles");
                });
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
