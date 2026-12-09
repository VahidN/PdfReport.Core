using iTextSharp.text;
using iTextSharp.text.pdf;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     PdfCells Shared Data
/// </summary>
public class CellSharedData
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public CellSharedData() => SummarySettings = new SummaryCellSettings();

    /// <summary>
    ///     Cell's overall row number value
    /// </summary>
    public int DataRowNumber { get; set; }

    /// <summary>
    ///     Cell's group number value
    /// </summary>
    public int GroupNumber { get; set; }

    /// <summary>
    ///     Defining how a property of MainTableDataSource should be rendered as a column's cell.
    /// </summary>
    public ColumnAttributes? PdfColumnAttributes { get; set; }

    /// <summary>
    ///     PDF Document object
    /// </summary>
    public required Document PdfDoc { get; set; }

    /// <summary>
    ///     PdfWriter object
    /// </summary>
    public required PdfWriter PdfWriter { get; set; }

    /// <summary>
    ///     Pages and groups summary values settings.
    /// </summary>
    public SummaryCellSettings? SummarySettings { get; set; }

    /// <summary>
    ///     Main table's template
    /// </summary>
    public required ITableTemplate Template { get; set; }
}
