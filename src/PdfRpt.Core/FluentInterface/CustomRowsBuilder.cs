using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Custom Rows Builder Class.
/// </summary>
public class CustomRowsBuilder
{
    /// <summary>
    ///     List of the cells of the current row.
    /// </summary>
    internal IList<CellData> RowCells { get; } = new List<CellData>();

    /// <summary>
    ///     Available data
    /// </summary>
    public EventsArguments? EventsArgs { get; set; }

    /// <summary>
    ///     Adds a new cell to the current row
    /// </summary>
    /// <param name="propertyName">Property name of the current cell</param>
    /// <param name="propertyValue">Property value of the current cell</param>
    /// <param name="formattedValue">Formatted Property value of the current cell</param>
    public void AddCell(string propertyName, object propertyValue, string? formattedValue = null)
        => RowCells.Add(new CellData
        {
            FormattedValue = formattedValue,
            PropertyName = propertyName,
            PropertyValue = propertyValue
        });

    /// <summary>
    ///     Adds a new cell to the current row
    /// </summary>
    /// <param name="propertyName">Property name of the current cell</param>
    /// <param name="propertyValue">Property value of the current cell</param>
    /// <param name="formattedValue">Formatted Property value of the current cell</param>
    public void AddCell<TEntity>(Expression<Func<TEntity, object?>> propertyName, object propertyValue,
        string? formattedValue = null)
        => RowCells.Add(new CellData
        {
            FormattedValue = formattedValue,
            PropertyName = PropertyHelper.Name(propertyName),
            PropertyValue = propertyValue
        });
}
