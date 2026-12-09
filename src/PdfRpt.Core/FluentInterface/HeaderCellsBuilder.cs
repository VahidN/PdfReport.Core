using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Header Cells Builder Class.
/// </summary>
public class HeaderCellsBuilder
{
    /// <summary>
    ///     Current Row's Data.
    /// </summary>
    public IList<CellData>? RowData { get; set; }

    /// <summary>
    ///     List of Summary Data.
    /// </summary>
    public IList<SummaryCellData>? SummaryData { get; set; }

    /// <summary>
    ///     List of Header Cells.
    /// </summary>
    internal List<CellAttributes?>? HeaderCells { get; } = [];

    /// <summary>
    ///     Adds a new cell
    /// </summary>
    /// <param name="cell">cell attributes</param>
    public void AddCell(CellAttributes cell) => HeaderCells?.Add(cell);
}
