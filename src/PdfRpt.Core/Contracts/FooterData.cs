using iTextSharp.text;
using iTextSharp.text.pdf;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     Footer callbacks data.
/// </summary>
public class FooterData
{
    /// <summary>
    ///     Current Page Number.
    /// </summary>
    public int CurrentPageNumber { get; set; }

    /// <summary>
    ///     Pdf Document Object.
    /// </summary>
    public required Document PdfDoc { get; set; }

    /// <summary>
    ///     PdfWriter Object.
    /// </summary>
    public required PdfWriter PdfWriter { get; set; }

    /// <summary>
    ///     Holds summary info of the main table's rows and cells.
    /// </summary>
    public IList<SummaryCellData>? SummaryData { get; set; }

    /// <summary>
    ///     This image will be filled with the total pages number of the document
    ///     at the end of the process.
    /// </summary>
    public required Image TotalPagesCountImage { get; set; }
}
