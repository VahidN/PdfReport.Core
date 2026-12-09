using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Helper;

/// <summary>
///     Merge multiple PDF files into one PDF file.
/// </summary>
public sealed class MergePdfDocuments : IDisposable
{
    private int _attachmentsCount;
    private Document? _document;
    private int _fileNumber;
    private int _overallPageNumber;
    private int _totalNumberOfPages;
    private PdfSmartCopy? _writer;

    static MergePdfDocuments() => PdfReader.AllowOpenWithFullPermissions = true; // Allows reading the protected files.

    /// <summary>
    ///     MergePdfDocuments adds a link to the attachments panel of Adobe reader automatically and
    ///     AttachmentsBookmarkLabel sets its display label.
    /// </summary>
    public required string AttachmentsBookmarkLabel { get; set; }

    /// <summary>
    ///     Input files list to merge. It can be a list of in-memory/MemoryStream PDF files too.
    /// </summary>
    public required IList<Stream> InputFileStreams { get; set; }

    /// <summary>
    ///     Defines metadata information of the Document.
    /// </summary>
    public required DocumentMetadata DocumentMetadata { get; set; }

    /// <summary>
    ///     Merged file's stream. It can be an in-memory/MemoryStream container too.
    /// </summary>
    public required Stream OutputFileStream { get; set; }

    /// <summary>
    ///     WriterCustomizer allows writing additional information to the final merged file.
    /// </summary>
    public Action<ImportedPageInfo>? WriterCustomizer { get; set; }

    public void Dispose()
    {
        _document?.Dispose();
        _writer?.Dispose();
    }

    /// <summary>
    ///     Start merging multiple PDF files into one PDF file.
    /// </summary>
    public void PerformMerge()
    {
        try
        {
            init();
            addMetadata();
            findTotalNumberOfPages();
            processInputFiles();
            addAttachmentsOutline();
            setOpenAction();
        }
        finally
        {
            freeResources();
        }
    }

    private void setOpenAction()
    {
        if (_document is null)
        {
            throw new InvalidOperationException(message: "_document is null");
        }

        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null");
        }

        _writer.SetOpenAction(PdfAction.GotoLocalPage(page: 1,
            new PdfDestination(PdfDestination.XYZ, left: 0, _document.PageSize.Height,
                zoom: 1), _writer));
    }

    private void init()
    {
        _document?.Dispose();
        _document = new Document();

        _writer?.Dispose();
        _writer = new PdfSmartCopy(_document, OutputFileStream);
        _writer.SetFullCompression();
        _document.Open();
    }

    private void addAttachment(AttachmentFile file)
    {
        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null");
        }

        var pdfDictionary = new PdfDictionary();
        pdfDictionary.Put(PdfName.Moddate, new PdfDate(DateTime.Now));

        var fs = PdfFileSpecification.FileEmbedded(_writer, filePath: "", file.FileName,
            file.Content, compress: true, mimeType: null,
            pdfDictionary);

        _writer.AddFileAttachment(fs);
    }

    private void addAttachmentsOutline()
    {
        if (_attachmentsCount <= 0)
        {
            return;
        }

        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null");
        }

        var action = PdfAction.JavaScript(code: "app.execMenuItem('ShowHideFileAttachment');", _writer);
        var rootOutline = _writer.DirectContent.RootOutline;

        _ = new PdfOutline(rootOutline, action, Invariant($"{AttachmentsBookmarkLabel} {_attachmentsCount}"));
    }

    private void addBookmark(PdfReader reader)
    {
        if (_document is null)
        {
            throw new InvalidOperationException(message: "_document is null");
        }

        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null");
        }

        var subject = getSubject(reader);
        var rootOutline = _writer.DirectContent.RootOutline;
        var name = Guid.NewGuid().ToString();
        _document.Add(new Chunk(content: " ").SetLocalDestination(name));
        _ = new PdfOutline(rootOutline, PdfAction.GotoLocalPage(name, isName: false), subject);
        _writer.ViewerPreferences = PdfWriter.PageModeUseOutlines;
    }

    private void addContentToPage(PdfReader reader, Rectangle size, PdfImportedPage page)
    {
        if (WriterCustomizer is null)
        {
            return;
        }

        if (_document is null)
        {
            throw new InvalidOperationException(message: "_document is null");
        }

        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null");
        }

        var stamp = _writer.CreatePageStamp(page);

        WriterCustomizer(new ImportedPageInfo
        {
            FileNumber = _fileNumber,
            Reader = reader,
            Stamp = stamp,
            PageSize = size,
            ImportedPage = page,
            CurrentPageNumber = _overallPageNumber,
            PdfDocument = _document,
            TotalNumberOfPages = _totalNumberOfPages
        });

        stamp.AlterContents();
    }

    private void addFilePages(Stream fileStream)
    {
        if (_document is null)
        {
            throw new InvalidOperationException(message: "_document is null");
        }

        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null");
        }

        _fileNumber++;
        _attachmentsCount += copyAttachments(fileStream);

        using var stream = fileStream = fileStream.ReopenForReading();
        using var reader = new PdfReader(fileStream);

        reader.ConsolidateNamedDestinations();

        addBookmark(reader);

        var numberOfPages = reader.NumberOfPages;

        for (var pageNumber = 1; pageNumber <= numberOfPages; pageNumber++)
        {
            var size = reader.GetPageSizeWithRotation(pageNumber);
            _document.SetPageSize(size);
            _document.NewPage();
            _overallPageNumber++;

            var page = _writer.GetImportedPage(reader, pageNumber);
            addContentToPage(reader, size, page);
            _writer.AddPage(page);
        }
    }

    private void addMetadata()
    {
#if NET40
        var version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
#else
        var version = typeof(MergePdfDocuments).GetTypeInfo().Assembly.GetName().Version?.ToString();
#endif

        if (_document is null)
        {
            throw new InvalidOperationException(message: "_document is null");
        }

        if (DocumentMetadata is not null)
        {
            _document.AddTitle(DocumentMetadata.Title);
            _document.AddSubject(DocumentMetadata.Subject);
            _document.AddAuthor(DocumentMetadata.Author);
            _document.AddCreator($"{DocumentMetadata.Application}, Using PdfRpt V{version}");
            _document.AddKeywords(DocumentMetadata.Keywords);
        }
        else
        {
            _document.AddCreator($"PdfRpt V{version}");
        }

        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null");
        }

        _writer.CreateXmpMetadata();
        _writer.SetPdfVersion(PdfWriter.PdfVersion15);
        _writer.RgbTransparencyBlending = true;
    }

    private int copyAttachments(Stream file)
    {
        var attachmentsCount = 0;

        var attachments = file.PerformExtraction();

        if (attachments.Count == 0)
        {
            return attachmentsCount;
        }

        foreach (var attachment in attachments)
        {
            addAttachment(attachment);
            attachmentsCount++;
        }

        return attachmentsCount;
    }

    private void findTotalNumberOfPages()
    {
        foreach (var fileStream in InputFileStreams)
        {
            using var reader = new PdfReader(fileStream);
            _totalNumberOfPages += reader.NumberOfPages;
            reader.Close();
        }
    }

    private void freeResources()
    {
        _writer?.Close();
        _document?.Close();
    }

    private string getSubject(PdfReader reader)
    {
        var subject = reader.Info[key: "Subject"];

        if (string.IsNullOrEmpty(subject))
        {
            subject = reader.Info[key: "Title"];
        }

        return string.IsNullOrEmpty(subject) ? Invariant($"File-{_fileNumber}") : subject;
    }

    private void processInputFiles()
    {
        foreach (var fileStream in InputFileStreams)
        {
            addFilePages(fileStream);
        }
    }
}
