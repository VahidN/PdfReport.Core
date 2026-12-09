using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;
using Rectangle = iTextSharp.text.Rectangle;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class QuestionsAcroFormPdfReport
{
    [TestMethod]
    public void Verify_QuestionsAcroFormPdfReport_Can_Be_Created()
    {
        var report = CreateQuestionsAcroFormPdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateQuestionsAcroFormPdfReport()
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
                                $"A very long text. A very long text. A very long text. A very long text. A very long text. A very long text. A very long text. {i}"),
                        Answer1 =
                            string.Create(CultureInfo.InvariantCulture,
                                $"A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. A very long item. {i}"),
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
                        template.PdfTemplate(
                            Path.Combine(TestUtils.GetBaseDir(), path2: "data", path3: "questionTemplate.pdf"),
                            (data, form, pdfStamper) =>
                            {
                                var id = data.GetSafeStringValueOf<Question>(x => x.Id);
                                form.SetField(name: "txtNumber", id);

                                var questionText = data.GetSafeStringValueOf<Question>(x => x.QuestionText);
                                form.SetField(name: "txtQuestion", questionText);

                                var answer1 = data.GetSafeStringValueOf<Question>(x => x.Answer1);
                                form.SetField(name: "txtItem1", answer1);

                                var answer2 = data.GetSafeStringValueOf<Question>(x => x.Answer2);
                                form.SetField(name: "txtItem2", answer2);

                                var answer3 = data.GetSafeStringValueOf<Question>(x => x.Answer3);
                                form.SetField(name: "txtItem3", answer3);

                                var answer4 = data.GetSafeStringValueOf<Question>(x => x.Answer4);
                                form.SetField(name: "txtItem4", answer4);

                                //Create a standard iTextSharp image and scale it to the form field's dimensions and place it where the field is
                                var picturePath = data.GetSafeStringValueOf<Question>(x => x.PicturePath);
                                var rectArray = form.GetFieldPositions(name: "txtImage");

                                var rect = new Rectangle(rectArray[1], rectArray[2], rectArray[3],
                                    rectArray[4]);

                                var img = picturePath.GetITextSharpImageFromImageFile();

                                //Scale it
                                img.ScaleAbsolute(rect.Width, rect.Height);

                                //Position it
                                img.SetAbsolutePosition(rect.Left, rect.Bottom);

                                //Add it to page 1 of the document
                                pdfStamper.GetOverContent(pageNum: 1).AddImage(img);
                            });
                    });
                });
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
