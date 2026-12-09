using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Helper;

/// <summary>
///     Extracting all of the document level attachments and file attachment annotations of a given PDF file.
/// </summary>
public static class ExtractPdfFileAttachments
{
    /// <summary>
    ///     Start extracting all of the document level attachments and file attachment annotations of a given PDF file.
    /// </summary>
    /// <param name="pdfFileStream">Input file's stream.</param>
    /// <returns>List of the extracted attachments.</returns>
    public static IList<AttachmentFile> PerformExtraction(this Stream pdfFileStream)
    {
        var results = new List<AttachmentFile>();

        PdfReader.AllowOpenWithFullPermissions = true; // Allows reading the protected files.

        using (pdfFileStream = pdfFileStream.ReopenForReading())
        {
            using var reader = new PdfReader(pdfFileStream);
            prepareAttachments(results, reader);
            reader.Close();

            return results;
        }
    }

    /// <summary>
    ///     Start extracting all of the document level attachments and file attachment annotations of a given PDF file.
    /// </summary>
    /// <param name="pdfFilePath">Input file's path.</param>
    /// <returns>List of the extracted attachments.</returns>
    public static IList<AttachmentFile> PerformExtraction(string pdfFilePath)
    {
        var results = new List<AttachmentFile>();

        PdfReader.AllowOpenWithFullPermissions = true; // Allows reading the protected files.
        using var reader = new PdfReader(pdfFilePath);
        prepareAttachments(results, reader);
        reader.Close();

        return results;
    }

    private static List<AttachmentFile> extractDocumentLevelAttachments(PdfReader reader)
    {
        var results = new List<AttachmentFile>();

        if (PdfReader.GetPdfObject(reader.Catalog.Get(PdfName.Names)) is not PdfDictionary names)
        {
            return [];
        }

        if (PdfReader.GetPdfObject(names.Get(PdfName.Embeddedfiles)) is not PdfDictionary files)
        {
            return [];
        }

        var filesMap = PdfNameTree.ReadTree(files);

        foreach (var item in filesMap.Values)
        {
            var filespec = PdfReader.GetPdfObject(item) as PdfDictionary;
            var file = extractFile(filespec);

            if (file is null)
            {
                continue;
            }

            results.Add(file);
        }

        return results;
    }

    private static AttachmentFile? extractFile(PdfDictionary? filespec)
    {
        if (filespec is null)
        {
            return null;
        }

        var type = PdfReader.GetPdfObject(filespec.Get(PdfName.TYPE)) as PdfName;

        if (!PdfName.F.Equals(type) && !PdfName.Filespec.Equals(type))
        {
            return null;
        }

        if (PdfReader.GetPdfObject(filespec.Get(PdfName.EF)) is not PdfDictionary ef)
        {
            return null;
        }

        if (PdfReader.GetPdfObject(filespec.Get(PdfName.F)) is not PdfString fn)
        {
            return null;
        }

        if (PdfReader.GetPdfObject(ef.Get(PdfName.F)) is not PrStream prs)
        {
            return null;
        }

        return new AttachmentFile
        {
            Content = PdfReader.GetStreamBytes(prs),
            FileName = fn.ToUnicodeString()
        };
    }

    private static List<AttachmentFile> extractFileAttachmentAnnotations(PdfReader reader)
    {
        var results = new List<AttachmentFile>();

        var numberOfPages = reader.NumberOfPages;

        for (var pageNumber = 1; pageNumber <= numberOfPages; ++pageNumber)
        {
            if (PdfReader.GetPdfObject(reader.GetPageN(pageNumber).Get(PdfName.Annots)) is not PdfArray annots)
            {
                continue;
            }

            foreach (var item in annots.ArrayList)
            {
                if (PdfReader.GetPdfObject(item) is not PdfDictionary annot)
                {
                    continue;
                }

                var subType = PdfReader.GetPdfObject(annot.Get(PdfName.Subtype)) as PdfName;

                if (!PdfName.Fileattachment.Equals(subType))
                {
                    continue;
                }

                var filespec = PdfReader.GetPdfObject(annot.Get(PdfName.Fs)) as PdfDictionary;
                var file = extractFile(filespec);

                if (file is null)
                {
                    continue;
                }

                results.Add(file);
            }
        }

        return results;
    }

    private static void prepareAttachments(List<AttachmentFile> results, PdfReader reader)
    {
        var documentLevelFiles = extractDocumentLevelAttachments(reader);

        if (documentLevelFiles is not null && documentLevelFiles.Count is not 0)
        {
            results.AddRange(documentLevelFiles);
        }

        var fileAttachmentAnnotations = extractFileAttachmentAnnotations(reader);

        if (fileAttachmentAnnotations is not null && fileAttachmentAnnotations.Count is not 0)
        {
            results.AddRange(fileAttachmentAnnotations);
        }
    }
}
