using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;
using PdfRpt.Core.PdfTable;

namespace PdfRpt.Core;

/// <summary>
///     PDF report generator class
/// </summary>
public sealed class PdfReportDocument : IDisposable
{
    private bool _disposed;

    private PdfGrid? _mainTable;
    private PdfConformance? _pdfConformance;
    private DocumentSettings? _pdfDocumentSettings;
    private Stream? _stream;

    /// <summary>
    ///     ctor
    /// </summary>
    public PdfReportDocument() => LastRenderedRowData = new LastRenderedRowData();

    /// <summary>
    ///     Summary cells data of the main table's columns
    /// </summary>
    public IList<SummaryCellData>? ColumnSummaryCellsData { get; }

    /// <summary>
    ///     Holds last result of the actual rendering engine of iTextSharp during its processes.
    /// </summary>
    public LastRenderedRowData LastRenderedRowData { get; }

    /// <summary>
    ///     It sets PdfStreamOutput to a new MemoryStream() and then returns the content as a byte array.
    /// </summary>
    public bool OutputAsByteArray { get; set; }

    /// <summary>
    ///     Close the document by closing the underlying stream. Its default value is true.
    ///     If you want to access the PDF stream after it has been created, set it to false.
    /// </summary>
    public bool CloseStream { get; set; } = true;

    /// <summary>
    ///     PDF Document object
    /// </summary>
    public Document? PdfDoc { get; private set; }

    /// <summary>
    ///     Reports' definition data
    /// </summary>
    public required IPdfReportData PdfRptData { get; set; }

    /// <summary>
    ///     PdfWriter object
    /// </summary>
    public PdfWriter? PdfWriter { get; private set; }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        PdfDoc?.Dispose();
        _disposed = true;
    }

    // Public Methods (1)

    /// <summary>
    ///     Start generating the report based on the PdfRptData
    /// </summary>
    public byte[]? GeneratePdf()
    {
        checkNullValues();

        PdfDoc?.Dispose();

        PdfDoc = new Document(DocumentSettings.GetPageSizeAndColor(PdfRptData.DocumentPreferences),
            PdfRptData.DocumentPreferences.PagePreferences.Margins.Left,
            PdfRptData.DocumentPreferences.PagePreferences.Margins.Right,
            PdfRptData.DocumentPreferences.PagePreferences.Margins.Top,
            PdfRptData.DocumentPreferences.PagePreferences.Margins.Bottom);

        var data = createPdf();

        if (!CloseStream)
        {
            // close the document without closing the underlying stream
            PdfWriter?.CloseStream = false;
        }

        PdfDoc?.Close();

        if (PdfWriter is not null && CloseStream)
        {
            PdfWriter.CloseStream = true;
            PdfWriter.Close();
            PdfWriter = null;
        }

        if (CloseStream)
        {
            _stream?.Dispose();
        }
        else
        {
            PdfRptData.PdfStreamOutput.Position = 0;
        }

        return data;
    }

    private void addMainTable()
    {
        var pdfRptRenderMainTable = new RenderMainTable
        {
            PdfRptData = PdfRptData,
            ColumnSummaryCellsData = ColumnSummaryCellsData,
            PdfDoc = PdfDoc,
            PdfWriter = PdfWriter,
            CurrentRowInfoData = LastRenderedRowData
        };

        pdfRptRenderMainTable.AddToDocument();

        _mainTable = pdfRptRenderMainTable.MainTable;
    }

    private void checkNullValues()
    {
        PdfRptData.DocumentPreferences.PagePreferences.Margins ??= new DocumentMargins
        {
            Bottom = 50,
            Left = 36,
            Right = 36,
            Top = 36
        };

        PdfRptData.DocumentPreferences.PagePreferences.Size ??= PageSize.A4;
    }

    private byte[]? createPdf()
    {
        if (OutputAsByteArray)
        {
            PdfRptData.PdfStreamOutput = new MemoryStream();
        }

        _stream = PdfRptData.PdfStreamOutput;
        initPdfWriter(_stream);
        initSettings();

        if (_pdfDocumentSettings is null)
        {
            throw new InvalidOperationException(message: "_pdfDocumentSettings is null");
        }

        _pdfDocumentSettings.ApplyBeforePdfDocOpenSettings();
        _pdfDocumentSettings.SetEncryption();

        if (PdfDoc is null)
        {
            throw new InvalidOperationException(message: "PdfDoc is null");
        }

        PdfDoc.Open();

        if (_pdfConformance is null)
        {
            throw new InvalidOperationException(message: "_pdfConformance is null");
        }

        _pdfConformance.SetColorProfile();

        var eventsArguments = new EventsArguments
        {
            PdfDoc = PdfDoc,
            PdfWriter = PdfWriter ?? throw new InvalidOperationException(message: "PdfWriter is null"),
            ColumnCellsSummaryData = ColumnSummaryCellsData,
            PageSetup = PdfRptData.DocumentPreferences,
            PdfFont = PdfRptData.PdfFont,
            PdfColumnsAttributes = PdfRptData.PdfColumnsAttributes,
            Table = null
        };

        PdfRptData.MainTableEvents?.DocumentOpened(eventsArguments);

        _pdfDocumentSettings.ApplySettings();
        _pdfDocumentSettings.AddFileAttachments();

        addMainTable();
        eventsArguments.Table = _mainTable ?? throw new InvalidOperationException(message: "MainTable is null");

        _pdfDocumentSettings.ApplySignature(_stream);

        PdfRptData.MainTableEvents?.DocumentClosing(new EventsArguments
        {
            PdfDoc = PdfDoc,
            PdfWriter = PdfWriter ?? throw new InvalidOperationException(message: "PdfWriter is null"),
            PdfStreamOutput = _stream,
            ColumnCellsSummaryData = ColumnSummaryCellsData,
            PageSetup = PdfRptData.DocumentPreferences,
            PdfFont = PdfRptData.PdfFont,
            PdfColumnsAttributes = PdfRptData.PdfColumnsAttributes,
            Table = _mainTable
        });

        return flushFileInBrowser();
    }

    private byte[]? flushFileInBrowser()
    {
        if (!OutputAsByteArray)
        {
            return null;
        }

        // close the document without closing the underlying stream
        PdfWriter?.CloseStream = false;
        PdfDoc?.Close();
        PdfRptData.PdfStreamOutput.Position = 0;

        // write pdf bytes to output stream
        return ((MemoryStream)PdfRptData.PdfStreamOutput).ToArray();
    }

    private void initPdfWriter(Stream stream)
    {
        PdfWriter = PdfWriter.GetInstance(PdfDoc, stream);

        PdfWriter.PageEvent = new PageEvents
        {
            PdfRptHeader = PdfRptData.Header,
            PageSetup = PdfRptData.DocumentPreferences,
            PdfRptFooter = PdfRptData.Footer,
            CurrentRowInfoData = LastRenderedRowData,
            ColumnSummaryCellsData = ColumnSummaryCellsData,
            MainTableEvents = PdfRptData.MainTableEvents,
            PdfFont = PdfRptData.PdfFont,
            PdfColumnsAttributes = PdfRptData.PdfColumnsAttributes!,
            Table = _mainTable!
        };

        _pdfConformance = new PdfConformance
        {
            PdfWriter = PdfWriter,
            PageSetup = PdfRptData.DocumentPreferences
        };

        _pdfConformance.SetConformanceLevel();
    }

    private void initSettings()
        => _pdfDocumentSettings = new DocumentSettings
        {
            DocumentSecurity = PdfRptData.DocumentSecurity,
            PageSetup = PdfRptData.DocumentPreferences,
            PdfDoc = PdfDoc ?? throw new InvalidOperationException(message: "PdfDoc is null."),
            PdfWriter = PdfWriter ?? throw new InvalidOperationException(message: "PdfWriter is null."),
            DocumentProperties = PdfRptData.DocumentPreferences.DocumentMetadata
        };
}
