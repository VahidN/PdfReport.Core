using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.VectorCharts;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class VectorBarChartPdfReport
{
    [TestMethod]
    public void Verify_VectorBarChartPdfReport_Can_Be_Created()
    {
        var report = CreateVectorBarChartPdfReport();
        TestUtils.VerifyPdfFileIsReadable(report);
    }

    public string CreateVectorBarChartPdfReport()
    {
        var fonts = new GenericFontProvider(TestUtils.GetVerdanaFontPath(), TestUtils.GetTahomaFontPath());

        var finalFile = Path.Combine(TestUtils.GetOutputFolder(), path2: "BarChartPdfReport.pdf");

        using var document = new Document(PageSize.A4);
        using var fileStream = new FileStream(finalFile, FileMode.Create);

        var writer = PdfWriter.GetInstance(document, fileStream);
        document.AddAuthor(author: "Vahid");
        document.Open();
        var canvas = writer.DirectContent;

        var items = new List<BarChartItem>
        {
            new(value: 10, label: "Item 1 caption", new BaseColor(red: 130, green: 197, blue: 91)),
            new(value: 100, label: "Item 2 caption", new BaseColor(red: 95, green: 182, blue: 85)),
            new(value: 60, label: "Item 3 caption", new BaseColor(red: 130, green: 197, blue: 91)),
            new(value: 70, label: "Item 4 caption", new BaseColor(red: 88, green: 89, blue: 91)),
            new(value: 120, label: "Item 5 caption", new BaseColor(red: 173, green: 216, blue: 230)),
            new(value: 0, label: "Item 6 caption", BaseColor.Yellow),
            new(value: 210, label: "Item 7 caption", BaseColor.Magenta),
            new(value: 150, label: "Item 8 caption", BaseColor.Orange),
            new(value: 50, label: "Item 9 caption", BaseColor.Pink),
            new(value: 20, label: "Item 10 caption", BaseColor.Cyan),
            new(value: 100, label: "Item 11 caption", BaseColor.Blue),
            new(value: 90, label: "عنوان آيتم 12", BaseColor.Green)
        };

        var img = new VerticalBarChart
        {
            PdfFont = fonts,
            ContentByte = canvas,
            Items = items
        }.Draw();

        document.Add(img);

        var img2 = new HorizontalBarChart
        {
            PdfFont = fonts,
            ContentByte = canvas,
            Items = items
        }.Draw();

        document.Add(img2);

        document.Close();

        return finalFile;
    }
}
