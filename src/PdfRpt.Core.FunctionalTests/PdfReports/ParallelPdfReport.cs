namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class ParallelPdfReport
{
    [TestMethod]
    public void Verify_ParallelPdfReport1_Can_Be_Created()
    {
        var tests = new List<Action>();

        for (var i = 0; i < 40; i++)
        {
            tests.Add(() => new InMemoryPdfReport().Verify_InMemoryPdfReport_Can_Be_Created());
        }

        Parallel.Invoke([.. tests]);
    }

    [TestMethod]
    public void Verify_ParallelPdfReport2_Can_Be_Created()
    {
        var tests = new List<Action>();
        int i;

        for (i = 0; i < 40; i++)
        {
            tests.Add(() => new HtmlCellTemplatePdfReport().CreateHtmlCellTemplatePdfReport().GenerateAsByteArray());
        }

        Parallel.Invoke([.. tests]);

        Assert.IsTrue(i == 40);
    }
}
