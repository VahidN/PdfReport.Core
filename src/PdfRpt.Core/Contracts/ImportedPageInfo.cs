using iTextSharp.text;
using iTextSharp.text.pdf;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     To add a new content to the imported page, use the PageStamp object.
/// </summary>
public class ImportedPageInfo
{
    /// <summary>
    ///     Current page's number.
    /// </summary>
    public int CurrentPageNumber { get; set; }

    /// <summary>
    ///     Current file's number.
    /// </summary>
    public int FileNumber { get; set; }

    /// <summary>
    ///     Current imported page's data.
    /// </summary>
    public required PdfImportedPage ImportedPage { get; set; }

    /// <summary>
    ///     Current page's size.
    /// </summary>
    public required Rectangle PageSize { get; set; }

    /// <summary>
    ///     Final PdfDocument object.
    /// </summary>
    public required Document PdfDocument { get; set; }

    /// <summary>
    ///     Current PdfReader Object.
    /// </summary>
    public required PdfReader Reader { get; set; }

    /// <summary>
    ///     Allows adding the new content to a PdfImportedPage.
    /// </summary>
    public required PdfCopy.PageStamp Stamp { get; set; }

    /// <summary>
    ///     Total Number Of all PDF files pages.
    /// </summary>
    public int TotalNumberOfPages { get; set; }
}
