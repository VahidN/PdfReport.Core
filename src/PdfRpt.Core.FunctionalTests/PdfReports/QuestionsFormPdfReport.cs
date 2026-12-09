using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.ColumnItemsTemplates;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class QuestionsFormPdfReport
{
    [TestMethod]
    public void Verify_QuestionsFormPdfReport_Can_Be_Created()
    {
        var report = CreateQuestionsFormPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateQuestionsFormPdfReport()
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
                template.BasicTemplate(BasicTemplate.SilverTemplate);
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);
            })
            .MainTableDataSource(dataSource =>
            {
                var listOfRows = new List<Question>();

                for (var i = 1; i <= 20; i++)
                {
                    listOfRows.Add(new Question
                    {
                        Id = i,
                        QuestionText =
                            string.Create(CultureInfo.InvariantCulture,
                                $"A very long text. A very long text. A very long text. A very long text. A very long text. A very long text. A very long text. A very long text. A very long text. متن {i}"),
                        Answer1 =
                            string.Create(CultureInfo.InvariantCulture,
                                $"A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. گزينه {i}"),
                        Answer2 =
                            string.Create(CultureInfo.InvariantCulture,
                                $"A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. {i}"),
                        Answer3 =
                            string.Create(CultureInfo.InvariantCulture,
                                $"A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. {i}"),
                        Answer4 = string.Create(CultureInfo.InvariantCulture,
                            $"A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. {i}"),
                        PicturePath = TestUtils.GetImagePath(fileName: "01.png")
                    });
                }

                dataSource.StronglyTypedList(listOfRows);
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .MainTableColumns(columns =>
            {
                columns.AddColumn(column =>
                {
                    column.PropertyName<Question>(x => x.Id);
                    column.HeaderCell(caption: "Questions");
                    column.Width(value: 1);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);

                    column.ColumnItemsTemplate(template =>
                    {
                        template.CustomTemplate(new EntryTemplate(PdfRunDirection.LeftToRight));
                    });
                });
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
