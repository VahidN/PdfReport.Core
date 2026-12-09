using iTextSharp.text;
using iTextSharp.text.pdf;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     Header callbacks data.
/// </summary>
public class HeaderData
{
    /// <summary>
    ///     Pdf Document Object.
    /// </summary>
    public required Document PdfDoc { get; set; }

    /// <summary>
    ///     PdfWriter Object.
    /// </summary>
    public required PdfWriter PdfWriter { get; set; }

    /// <summary>
    ///     Cells of the new group's first row. It can be null.
    /// </summary>
    public IList<CellData>? NewGroupInfo { get; set; }

    /// <summary>
    ///     Holds summary info of the main table's rows and cells.
    /// </summary>
    public IList<SummaryCellData>? SummaryData { get; set; }
}
