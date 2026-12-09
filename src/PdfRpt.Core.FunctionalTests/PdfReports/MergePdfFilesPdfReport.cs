using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class MergePdfFilesPdfReport
{
    [TestMethod]
    public void Verify_MergePdfFilesPdfReport_Can_Be_Created()
    {
        var report = CreateMergePdfFilesPdfReport();
        TestUtils.VerifyPdfFileIsReadable(report);
    }

    public string CreateMergePdfFilesPdfReport() => mergeMultipleReports();

    private static string mergeMultipleReports()
    {
        var rpt1 = new IListPdfReport().CreateIListPdfReport();
        var rpt2 = new HexDumpPdfReport().CreateHexDumpPdfReport();

        var finalMergedFile = Path.Combine(TestUtils.GetOutputFolder(), path2: "mergedFile.pdf");

        using var mergePdfDocuments = new MergePdfDocuments
        {
            AttachmentsBookmarkLabel = "Attachments",
            InputFileStreams = new Stream[]
            {
                new FileStream(rpt1.FileName!, FileMode.Open, FileAccess.Read,
                    FileShare.Read),
                new FileStream(rpt2.FileName!, FileMode.Open, FileAccess.Read,
                    FileShare.Read)
            },
            DocumentMetadata = new DocumentMetadata
            {
                Author = "Vahid",
                Application = "PdfRpt",
                Keywords = "Test",
                Subject = "MergePdfFiles Rpt.",
                Title = "Test"
            },
            OutputFileStream = new FileStream(finalMergedFile, FileMode.Create)
        };

        mergePdfDocuments.WriterCustomizer = addNewPageNumbersToFinalMergedFile;

        mergePdfDocuments.PerformMerge();

        foreach (var stream in mergePdfDocuments.InputFileStreams)
        {
            stream?.Dispose();
        }

        mergePdfDocuments.OutputFileStream?.Dispose();

        return finalMergedFile;
    }

    private static void addNewPageNumbersToFinalMergedFile(ImportedPageInfo importedPageInfo)
    {
        var bottomMargin = importedPageInfo.PdfDocument.BottomMargin;
        var pageSize = importedPageInfo.PageSize;
        var contentByte = importedPageInfo.Stamp.GetOverContent();

        // hide the old footer
        contentByte.SaveState();
        contentByte.SetColorFill(BaseColor.White);

        contentByte.Rectangle(x: 0, y: 0, pageSize.Width,
            bottomMargin);

        contentByte.Fill();
        contentByte.RestoreState();

        // write the new page numbers
        var center = (pageSize.Left + pageSize.Right) / 2;

        ColumnText.ShowTextAligned(contentByte, Element.ALIGN_CENTER,
            new Phrase(string.Create(CultureInfo.InvariantCulture,
                $"Page {importedPageInfo.CurrentPageNumber}/{importedPageInfo.TotalNumberOfPages}")), center,
            pageSize.GetBottom(margin: 25), rotation: 0, PdfWriter.RUN_DIRECTION_LTR,
            arabicOptions: 0);
    }
}
