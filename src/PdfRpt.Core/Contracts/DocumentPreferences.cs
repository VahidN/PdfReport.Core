namespace PdfRpt.Core.Contracts;

/// <summary>
///     Document settings
/// </summary>
public class DocumentPreferences
{
    /// <summary>
    ///     Pages Preferences
    /// </summary>
    public required PagePreferences PagePreferences { get; set; }

    /// <summary>
    ///     Wrapping the main table in multiple columns per page.
    ///     Leave it as null if you don't want to use it.
    /// </summary>
    public MultipleColumnsPerPage? MultipleColumnsPerPage { get; set; }

    /// <summary>
    ///     Add a diagonal watermark text to each page
    ///     Leave it as null if you don't want to use it.
    /// </summary>
    public DiagonalWatermark? DiagonalWatermark { get; set; }

    /// <summary>
    ///     Holds MainTable's general properties.
    /// </summary>
    public required MainTablePreferences MainTablePreferences { get; set; }

    /// <summary>
    ///     Indicates default values of print dialog box.
    /// </summary>
    public PrintingPreferences? PrintingPreferences { get; set; }

    /// <summary>
    ///     Specifies the Adobe Reader's settings when a document is opened.
    /// </summary>
    public PdfViewerPreferences? ViewerPreferences { get; set; }

    /// <summary>
    ///     Pdf document's meta-data properties
    /// </summary>
    public DocumentMetadata? DocumentMetadata { get; set; }

    /// <summary>
    ///     Adds the optional file attachments at the document level.
    ///     To make The attachments panel visible automatically, Set the DocumentPreferences.ViewerPreferences.PageMode to
    ///     ViewerPageMode.UseAttachments.
    /// </summary>
    public IList<FileAttachment>? FileAttachments { get; set; }

    /// <summary>
    ///     Applies Compression. It can be null.
    /// </summary>
    public CompressionSettings? CompressionSettings { get; set; }

    /// <summary>
    ///     Sets the desired exporters such as ExportToExcel.
    ///     It can be null.
    /// </summary>
    public IList<IDataExporter>? ExportSettings { get; set; }

    /// <summary>
    ///     Groups preferences.
    /// </summary>
    public GroupsPreferences? GroupsPreferences { get; set; }

    /// <summary>
    ///     Promises predictable and consistent output for press printing.
    ///     Choose None (default value), if you want a shiny PDF with transparent images
    ///     and the document should be encrypted or needs embedded files.
    /// </summary>
    public PdfXConformance ConformanceLevel { get; set; }
}
