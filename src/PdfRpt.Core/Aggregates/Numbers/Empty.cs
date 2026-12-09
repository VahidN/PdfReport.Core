using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Aggregates.Numbers;

/// <summary>
///     Empty function class.
/// </summary>
public class Empty : IAggregateFunction
{
    /// <summary>
    ///     Fires before rendering of this cell.
    ///     Now you have time to manipulate the received object and apply your custom formatting function.
    ///     It can be null.
    /// </summary>
    public Func<object?, string?>? DisplayFormatFormula { get; set; }

    /// <summary>
    ///     Returns current groups' aggregate value.
    /// </summary>
    public object GroupValue => "";

    /// <summary>
    ///     Returns current row's aggregate value without considering the presence of the groups.
    /// </summary>
    public object OverallValue => "";

    /// <summary>
    ///     Fires after adding a cell to the main table.
    /// </summary>
    /// <param name="cellDataValue">Current cell's data</param>
    /// <param name="isNewGroupStarted">Indicated starting a new group</param>
    public void CellAdded(object? cellDataValue, bool isNewGroupStarted)
    {
    }

    /// <summary>
    ///     A general method which takes a list of data and calculates its corresponding aggregate value.
    ///     It will be used to calculate the aggregate value of each pages individually, with considering the previous pages
    ///     data.
    /// </summary>
    /// <param name="columnCellsSummaryData">List of data</param>
    /// <returns>Aggregate value</returns>
    public object ProcessingBoundary(IList<SummaryCellData>? columnCellsSummaryData) => "";
}
