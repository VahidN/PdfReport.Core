namespace PdfRpt.Core.Contracts;

/// <summary>
///     Adding a file attachment at the document level.
/// </summary>
public class FileAttachment
{
    /// <summary>
    ///     File's path.
    /// </summary>
    public required string FilePath { get; set; }

    /// <summary>
    ///     File's description.
    /// </summary>
    public required string Description { get; set; }
}
