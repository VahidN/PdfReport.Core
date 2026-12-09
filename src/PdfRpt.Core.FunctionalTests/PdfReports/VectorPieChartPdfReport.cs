using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.VectorCharts;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class VectorPieChartPdfReport
{
    [TestMethod]
    public void Verify_VectorPieChartPdfReport_Can_Be_Created()
    {
        var report = CreateVectorPieChartPdfReport();
        TestUtils.VerifyPdfFileIsReadable(report);
    }

    public string CreateVectorPieChartPdfReport()
    {
        var fonts = new GenericFontProvider(TestUtils.GetTahomaFontPath(), TestUtils.GetVerdanaFontPath());

        var finalFile = Path.Combine(TestUtils.GetOutputFolder(), path2: "PieChartPdfReport.pdf");

        using var document = new Document(PageSize.A4);

        using var fileStream = new FileStream(finalFile, FileMode.Create);

        var writer = PdfWriter.GetInstance(document, fileStream);
        document.AddAuthor(author: "Vahid");
        document.Open();
        var canvas = writer.DirectContent;

        var img = new PieChart
        {
            Direction = PdfRunDirection.RightToLeft,
            ContentByte = canvas,
            PdfFont = fonts,
            Segments = new List<PieChartSegment>
            {
                new(value: 100, new BaseColor(red: 130, green: 197, blue: 91), label: "عنوان يك"),
                new(value: 80, new BaseColor(red: 95, green: 182, blue: 85), label: "عنوان دو"),
                new(value: 60, new BaseColor(red: 88, green: 89, blue: 91), label: "عنوان سه"),
                new(value: 50, new BaseColor(red: 67, green: 66, blue: 61), label: "عنوان چهار"),
                new(value: 50, new BaseColor(red: 173, green: 216, blue: 230), label: "عنوان پنچ")
            }
        }.Draw();

        document.Add(img);

        var img2 = new PieChart
        {
            ContentByte = canvas,
            PdfFont = fonts,
            Segments = new List<PieChartSegment>
            {
                new(value: 5, new BaseColor(red: 130, green: 197, blue: 91), label: "Title 1"),
                new(value: 60, new BaseColor(red: 95, green: 182, blue: 85), label: "Title 2"),
                new(value: 35, new BaseColor(red: 88, green: 89, blue: 91), label: "Title 3"),
                new(value: 0, new BaseColor(red: 67, green: 66, blue: 61), label: "Title 4")
            }
        }.Draw();

        img2.SetAbsolutePosition(absoluteX: 310, absoluteY: 620);
        img2.ScalePercent(percent: 150);
        document.Add(img2);

        document.Close();

        return finalFile;
    }
}
