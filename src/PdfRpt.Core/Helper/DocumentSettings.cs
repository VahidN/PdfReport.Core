using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Security;
#if NET40
using PdfRpt.Core.Core.Helper;
#endif

namespace PdfRpt.Core.Helper;

/// <summary>
///     General PDF Document Settings
/// </summary>
public class DocumentSettings
{
    private readonly Dictionary<PdfVersion, PdfName> _pdfVersion = new()
    {
        {
            PdfVersion.Version12, PdfWriter.PdfVersion12
        },
        {
            PdfVersion.Version13, PdfWriter.PdfVersion13
        },
        {
            PdfVersion.Version14, PdfWriter.PdfVersion14
        },
        {
            PdfVersion.Version15, PdfWriter.PdfVersion15
        },
        {
            PdfVersion.Version16, PdfWriter.PdfVersion16
        },
        {
            PdfVersion.Version17, PdfWriter.PdfVersion17
        }
    };

    private PdfName? _pdfVersionName;

    /// <summary>
    ///     PdfWriter Object
    /// </summary>
    public required PdfWriter PdfWriter { get; set; }

    /// <summary>
    ///     Sets the encryption options for this document.
    ///     Leave it as null if you don't want to use it.
    /// </summary>
    public DocumentSecurity? DocumentSecurity { get; set; }

    /// <summary>
    ///     Document settings.
    /// </summary>
    public DocumentPreferences? PageSetup { get; set; }

    private bool isCompressionEnabled => PageSetup?.CompressionSettings is not null &&
                                         (PageSetup.CompressionSettings.EnableCompression ||
                                          PageSetup.CompressionSettings.EnableFullCompression);

    /// <summary>
    ///     Document object
    /// </summary>
    public required Document PdfDoc { get; set; }

    /// <summary>
    ///     Pdf document's meta-data properties
    /// </summary>
    public DocumentMetadata? DocumentProperties { get; set; }

    /// <summary>
    ///     Some settings should be called before PdfDoc.Open().
    /// </summary>
    public void ApplyBeforePdfDocOpenSettings()
    {
        setPdfVersion();
        setCompressionLevel();
    }

    /// <summary>
    ///     Apply initial settings
    /// </summary>
    public void ApplySettings()
    {
        setInitialDocumentZoomPercent();
        addMetadata();
        applyPrintingPreferences();
        addAutoPrint();
        applyViewerSettings();
    }

    private void setCompressionLevel()
    {
        if (!isCompressionEnabled)
        {
            return;
        }

        if (_pdfVersionName is null)
        {
            throw new InvalidOperationException(message: "_pdfVersionName is null");
        }

        var version = _pdfVersionName.ToString().Replace(oldValue: "/", newValue: "", StringComparison.Ordinal);

        if (PageSetup is not null && double.Parse(version, CultureInfo.InvariantCulture) >= 1.5)
        {
            if (PdfWriter is null)
            {
                throw new InvalidOperationException(message: "PdfWriter is null");
            }

            if (PageSetup.CompressionSettings?.EnableFullCompression == true)
            {
                PdfWriter.SetFullCompression();
            }
            else
            {
                PdfWriter.CompressionLevel = (int?)PageSetup.CompressionSettings?.CompressionLevel ??
                                             (int)CompressionLevel.Default;
            }
        }
    }

    private void setPdfVersion()
    {
        _pdfVersionName = new PdfName(name: "1.5");

        if (PageSetup?.ViewerPreferences is not null)
        {
            _pdfVersionName = _pdfVersion[PageSetup.ViewerPreferences.PdfVersion];
        }

        PdfWriter.SetPdfVersion(_pdfVersionName);
    }

    private void applyPrintingPreferences()
    {
        var printingPreferences = PageSetup?.PrintingPreferences;

        if (printingPreferences is null)
        {
            return;
        }

        if (printingPreferences.PrintScaling == PrintScaling.None)
        {
            PdfWriter.AddViewerPreference(PdfName.Printscaling, PdfName.None);
        }

        if (printingPreferences.PrintScaling == PrintScaling.Default)
        {
            PdfWriter.AddViewerPreference(PdfName.Printscaling, PdfName.Appdefault);
        }

        if (printingPreferences.PrintSide == PrintSide.Simplex)
        {
            PdfWriter.AddViewerPreference(PdfName.Duplex, PdfName.Simplex);
        }

        if (printingPreferences.PrintSide == PrintSide.DuplexFlipShortEdge)
        {
            PdfWriter.AddViewerPreference(PdfName.Duplex, PdfName.Duplexflipshortedge);
        }

        if (printingPreferences.PrintSide == PrintSide.DuplexFlipLongEdge)
        {
            PdfWriter.AddViewerPreference(PdfName.Duplex, PdfName.Duplexfliplongedge);
        }

        if (printingPreferences.PickTrayByPdfSize)
        {
            PdfWriter.AddViewerPreference(PdfName.Picktraybypdfsize, PdfBoolean.Pdftrue);
        }

        if (printingPreferences.NumberOfCopies is >= 2 and <= 5)
        {
            PdfWriter.AddViewerPreference(PdfName.Numcopies, new PdfNumber(printingPreferences.NumberOfCopies));
        }
    }

    private void applyViewerSettings()
    {
        var viewerSettings = PageSetup?.ViewerPreferences;

        if (viewerSettings is null)
        {
            return;
        }

        if (PageSetup?.FileAttachments is not null || PageSetup?.ExportSettings is not null)
        {
            if (PageSetup.ConformanceLevel != PdfXConformance.PDFXNONE)
            {
                throw new InvalidOperationException(message: "Embedded files are not allowed in PDF/A standard.");
            }

            viewerSettings.PageMode = ViewerPageMode.UseAttachments;
        }

        var settings = PdfWriter.PageLayoutSinglePage;

        if (viewerSettings.PageLayout != ViewerPageLayout.SinglePage)
        {
            settings = (int)viewerSettings.PageLayout;
        }

        if (viewerSettings.PageMode != ViewerPageMode.UseNone)
        {
            settings |= (int)viewerSettings.PageMode;
        }

        if (viewerSettings.PageMode == ViewerPageMode.FullScreen &&
            viewerSettings.NonFullScreenPageMode != NonFullScreenPageMode.UseNone)
        {
            settings |= (int)viewerSettings.NonFullScreenPageMode;
        }

        if (viewerSettings.ViewerPreferences is not null and not ViewerPreferences.None)
        {
            settings |= (int)viewerSettings.ViewerPreferences;
        }

        settings |= (int)viewerSettings.PagesDirection;
        PdfWriter.ViewerPreferences = settings;
    }

    /// <summary>
    ///     Enable Encryption
    /// </summary>
    public void SetEncryption()
        => new EncryptionWorker
        {
            DocumentSecurity = DocumentSecurity,
            PdfDoc = PdfDoc,
            PdfWriter = PdfWriter
        }.ApplyEncryption();

    /// <summary>
    ///     Applies a digital signature to a document
    /// </summary>
    public void ApplySignature(Stream pdfStreamOutput)
        => new EncryptionWorker
        {
            DocumentSecurity = DocumentSecurity,
            PdfDoc = PdfDoc,
            PdfWriter = PdfWriter
        }.ApplySignature(pdfStreamOutput);

    private void setInitialDocumentZoomPercent()
    {
        if (PageSetup?.ViewerPreferences is null)
        {
            return;
        }

        var zoom = PageSetup.ViewerPreferences.ZoomPercent.ApproxEquals(f2: 0)
            ? 1
            : PageSetup.ViewerPreferences.ZoomPercent / 100;

        var pdfDest = new PdfDestination(PdfDestination.XYZ, left: 0, PdfDoc.PageSize.Height,
            zoom);

        var action = PdfAction.GotoLocalPage(page: 1, pdfDest, PdfWriter);
        PdfWriter.SetOpenAction(action);
    }

    private void addMetadata()
    {
#if NET40
        var version = Assembly.GetExecutingAssembly().GetName().Version.ToString();
#else
        var version = typeof(DocumentSettings).GetTypeInfo().Assembly.GetName().Version?.ToString();
#endif

        if (DocumentProperties is not null)
        {
            PdfDoc.AddTitle(DocumentProperties.Title);
            PdfDoc.AddSubject(DocumentProperties.Subject);
            PdfDoc.AddAuthor(DocumentProperties.Author);
            PdfDoc.AddCreator($"{DocumentProperties.Application}, Using PdfRpt V{version}");
            PdfDoc.AddKeywords(DocumentProperties.Keywords);
        }
        else
        {
            PdfDoc.AddCreator($"PdfRpt V{version}");
        }

        PdfWriter.CreateXmpMetadata();
    }

    private void addAutoPrint()
    {
        if (PageSetup?.PrintingPreferences is null)
        {
            return;
        }

        if (PageSetup.PrintingPreferences.ShowPrintDialogAutomatically)
        {
            PdfWriter.AddJavaScript(code: "this.print(true);");
        }
    }

    /// <summary>
    ///     Adds all of the file attachments.
    /// </summary>
    public void AddFileAttachments()
    {
        if (PageSetup?.FileAttachments is null || PageSetup.FileAttachments.Count == 0)
        {
            return;
        }

        foreach (var file in PageSetup.FileAttachments)
        {
            var fileInfo = new FileInfo(file.FilePath);
            var pdfDictionary = new PdfDictionary();
            pdfDictionary.Put(PdfName.Moddate, new PdfDate(fileInfo.LastWriteTime));

            var fs = PdfFileSpecification.FileEmbedded(PdfWriter, file.FilePath, fileInfo.Name,
                fileStore: null, compress: true, mimeType: null,
                pdfDictionary);

            PdfWriter.AddFileAttachment(file.Description, fs);
        }
    }

    /// <summary>
    ///     Sets the PageSize and its background color.
    /// </summary>
    /// <returns>PageSize info</returns>
    public static Rectangle GetPageSizeAndColor(DocumentPreferences pageSetup)
    {
        if (pageSetup is null)
        {
            throw new ArgumentNullException(nameof(pageSetup));
        }

        var originalPageSize = pageSetup.PagePreferences.Orientation == PageOrientation.Landscape
            ? pageSetup.PagePreferences.Size.Rotate()
            : pageSetup.PagePreferences.Size;

        var notRotatedPageSize = new Rectangle(originalPageSize.Left, originalPageSize.Bottom, originalPageSize.Width,
            originalPageSize.Height);

        if (pageSetup.PagePreferences.PagesBackgroundColor != null)
        {
            notRotatedPageSize.BackgroundColor =
                new BaseColor(pageSetup.PagePreferences.PagesBackgroundColor.Value.ToArgb());
        }

        return notRotatedPageSize;
    }
}
