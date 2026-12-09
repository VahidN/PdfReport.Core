namespace PdfRpt.Core.Contracts;

/// <summary>
///     PdfCell's Raw Data
/// </summary>
public class CellRowData
{
    /// <summary>
    ///     Contains actual row's fields values from TableDataSource and CalculatedFieldFormula.
    /// </summary>
    public IList<CellData>? TableRowData { get; set; }

    /// <summary>
    ///     Cell's row type value.
    /// </summary>
    public RowType PdfRowType { get; set; }

    /// <summary>
    ///     Cell's raw data value.
    /// </summary>
    public object? Value { get; set; }

    /// <summary>
    ///     Formatted Property value of the current cell.
    /// </summary>
    public string? FormattedValue { get; set; }

    /// <summary>
    ///     Cell's index.
    /// </summary>
    public int ColumnNumber { get; set; }

    /// <summary>
    ///     Last rendered row number which can be different in multiple groups
    /// </summary>
    public int LastRenderedRowNumber { get; set; }

    /// <summary>
    ///     Field name of the current column's cells
    ///     If it's a RowNumber or CalculatedField, it can be an arbitrary string
    /// </summary>
    public string? PropertyName { get; set; }

    /// <summary>
    ///     Type of the  Property.
    /// </summary>
    public Type? PropertyType { get; set; }

    /// <summary>
    ///     Current cell's template.
    /// </summary>
    public IColumnItemsTemplate? CellTemplate { get; set; }
}
