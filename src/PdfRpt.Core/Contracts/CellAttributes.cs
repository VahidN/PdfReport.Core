namespace PdfRpt.Core.Contracts;

/// <summary>
///     A wrapper class around important main table's cells attributes
/// </summary>
public class CellAttributes
{
    /// <summary>
    ///     Basic properties of the main table's cells
    /// </summary>
    public required CellBasicProperties BasicProperties { get; set; }

    /// <summary>
    ///     Cell's template
    /// </summary>
    public IColumnItemsTemplate? ItemTemplate { get; set; }

    /// <summary>
    ///     PdfCells Shared Data
    /// </summary>
    public CellSharedData? SharedData { get; set; }

    /// <summary>
    ///     PdfCell's Raw Data
    /// </summary>
    public required CellRowData RowData { get; set; }
}
