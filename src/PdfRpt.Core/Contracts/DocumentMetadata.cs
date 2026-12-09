namespace PdfRpt.Core.Contracts;

/// <summary>
///     Defines metadata information of the Document.
/// </summary>
public class DocumentMetadata
{
    /// <summary>
    ///     Adds the title to a Document.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    ///     Adds the subject to a Document.
    /// </summary>
    public string? Subject { get; set; }

    /// <summary>
    ///     Adds the author to a Document.
    /// </summary>
    public string? Author { get; set; }

    /// <summary>
    ///     Adds the creator to a Document.
    /// </summary>
    public string? Application { get; set; }

    /// <summary>
    ///     Adds the keywords to a Document.
    /// </summary>
    public string? Keywords { get; set; }
}
