using PdfRpt.Core.Aggregates.Numbers;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core;

/// <summary>
///     Predefined aggregate functions provider
/// </summary>
public class AggregateProvider : IAggregateFunction
{
    /// <summary>
    ///     Predefined aggregate functions provider
    /// </summary>
    /// <param name="aggregateFunction">A set of a predefined aggregate functions.</param>
    public AggregateProvider(AggregateFunction aggregateFunction)
        => ColumnAggregateFunction = aggregateFunction switch
        {
            AggregateFunction.Average => new Average
            {
                DisplayFormatFormula = DisplayFormatFormula
            },
            AggregateFunction.Maximum => new Maximum
            {
                DisplayFormatFormula = DisplayFormatFormula
            },
            AggregateFunction.Minimum => new Minimum
            {
                DisplayFormatFormula = DisplayFormatFormula
            },
            AggregateFunction.StdDev => new StdDev
            {
                DisplayFormatFormula = DisplayFormatFormula
            },
            AggregateFunction.Sum => new Sum
            {
                DisplayFormatFormula = DisplayFormatFormula
            },
            AggregateFunction.Variance => new Variance
            {
                DisplayFormatFormula = DisplayFormatFormula
            },
            AggregateFunction.Empty => new Empty
            {
                DisplayFormatFormula = DisplayFormatFormula
            },
            _ => throw new NotSupportedException(message: "Please select a defined IAggregateFunction.")
        };

    /// <summary>
    ///     Column's AggregateFunction
    /// </summary>
    public IAggregateFunction ColumnAggregateFunction { get; }

    /// <summary>
    ///     Fires before rendering of this cell.
    ///     Now you have time to manipulate the received object and apply your custom formatting function.
    ///     It can be null.
    /// </summary>
    public Func<object?, string?>? DisplayFormatFormula { get; set; }

    /// <summary>
    ///     Returns current groups' aggregate value.
    /// </summary>
    public object GroupValue => ColumnAggregateFunction.GroupValue;

    /// <summary>
    ///     Returns current row's aggregate value without considering the presence of the groups.
    /// </summary>
    public object OverallValue => ColumnAggregateFunction.OverallValue;

    /// <summary>
    ///     Fires after adding a cell to the main table.
    /// </summary>
    /// <param name="cellDataValue">Current cell's data</param>
    /// <param name="isNewGroupStarted">Indicated starting a new group</param>
    public void CellAdded(object? cellDataValue, bool isNewGroupStarted)
        => ColumnAggregateFunction.CellAdded(cellDataValue, isNewGroupStarted);

    /// <summary>
    ///     A general method which takes a list of data and calculates its corresponding aggregate value.
    ///     It will be used to calculate the aggregate values of each pages individually, without considering the previous
    ///     pages data.
    /// </summary>
    /// <param name="columnCellsSummaryData">List of data</param>
    /// <returns>Aggregate value</returns>
    public object ProcessingBoundary(IList<SummaryCellData>? columnCellsSummaryData)
        => ColumnAggregateFunction.ProcessingBoundary(columnCellsSummaryData);
}
