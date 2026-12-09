using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class MergeMultiplePdfFilesPdfReport
{
    [TestMethod]
    [DataRow(FileAccess.Read)]
    [DataRow(FileAccess.ReadWrite)]
    public void Verify_MergeMultiplePdfFilesPdfReport_Can_Be_Created(FileAccess fileAccessMode)
    {
        WriteLine($"Testing with FileAccess -> {fileAccessMode}");

        // Generate test pdfs
        var generatedFiles = new string[3];

        for (var i = 0; i < generatedFiles.Length; i++)
        {
            var filename = string.Create(CultureInfo.InvariantCulture, $"{fileAccessMode}_temp_{i}.pdf");

            using (Stream outputFileStream = new FileStream(filename, FileMode.Create))
            {
                using var doc = new Document(PageSize.A4);
                var writer = PdfWriter.GetInstance(doc, outputFileStream);
                doc.Open();

                doc.Add(new Phrase(string.Create(CultureInfo.InvariantCulture,
                    $"Reproduce ReopenForReading Bug : Loop {i}")));

                doc.Close();
            }

            generatedFiles[i] = filename;
            WriteLine($"Created {filename}");
        }

        var inputStreams = generatedFiles.Select(n => (Stream)new FileStream(n, FileMode.Open, fileAccessMode))
            .ToList();

        var mergedFilename = $"{fileAccessMode}_merged.pdf";

        using var mergePdfDocuments = new MergePdfDocuments
        {
            AttachmentsBookmarkLabel = "Attachments",
            InputFileStreams = inputStreams,
            DocumentMetadata = new DocumentMetadata
            {
                Title = "Test Merge"
            },
            OutputFileStream = new FileStream(mergedFilename, FileMode.Create)
        };

        mergePdfDocuments.PerformMerge();
        WriteLine($"Created merged pdf: {mergedFilename}");

        // clean up streams we opened
        foreach (var stream in inputStreams)
        {
            stream?.Close();
            stream?.Dispose();
        }

        // also clean merged pdf streams just in case
        foreach (var stream in mergePdfDocuments.InputFileStreams)
        {
            stream?.Close();
            stream?.Dispose();
        }

        mergePdfDocuments.OutputFileStream.Close();
        mergePdfDocuments.OutputFileStream.Dispose();

        // try delete temp files
        foreach (var tempFile in generatedFiles)
        {
            File.Delete(tempFile);
            WriteLine($"Deleted {tempFile}");
        }

        Assert.IsTrue(File.Exists(mergedFilename));

        File.Delete(mergedFilename);
        WriteLine($"Deleted {mergedFilename}");
        WriteLine(value: "-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");
    }
}
