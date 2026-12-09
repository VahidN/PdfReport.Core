using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class MergeInMemoryPdfFilesPdfReport
{
    [TestMethod]
    public void Verify_MergeInMemoryPdfFilesPdfReport_Can_Be_Created()
    {
        var report = CreateMergeInMemoryPdfFilesPdfReport();
        TestUtils.VerifyPdfFileIsReadable(report);
    }

    public string CreateMergeInMemoryPdfFilesPdfReport() => mergeMultipleReports();

    private static string mergeMultipleReports()
    {
        // It's an in-memory PDF report
        var file1ContentBytes = new PdfReportToArray().CreatePdfReport();

        var file1Path = Path.Combine(TestUtils.GetOutputFolder(), path2: "PdfReportToArray.pdf");
        File.WriteAllBytes(file1Path, file1ContentBytes);

        using var mergedFileStream = new MemoryStream();

        using var mergePdfDocuments = new MergePdfDocuments
        {
            DocumentMetadata = new DocumentMetadata
            {
                Author = "Vahid",
                Application = "PdfRpt",
                Keywords = "Test",
                Subject = "MergePdfFiles Rpt.",
                Title = "Test"
            },
            InputFileStreams = new Stream[]
            {
                // Using the input in-memory PDF report(s)
                new MemoryStream(file1ContentBytes),
                new MemoryStream(file1ContentBytes)
            },
            OutputFileStream = mergedFileStream,
            AttachmentsBookmarkLabel = "Attachment(s) "
        };

        mergePdfDocuments.WriterCustomizer = importedPageInfo =>
        {
            addNewPageNumbersToFinalMergedFile(importedPageInfo);
        };

        mergePdfDocuments.PerformMerge();

        // It's still an in-memory PDF file. Save it to a file or flush it in the browser.
        var mergedFileContentBytes = mergedFileStream.ToArray();

        // Save it to a file.
        var finalMergedFile = Path.Combine(TestUtils.GetOutputFolder(), path2: "mergedFile2.pdf");
        File.WriteAllBytes(finalMergedFile, mergedFileContentBytes);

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
