using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Aggregates.Numbers;

/// <summary>
///     Maximum function class.
///     It only works with numbers. If you want to apply it on other data types, you need to create your own
///     AggregateFunction by implementing the IAggregateFunc.
/// </summary>
public class Maximum : IAggregateFunction
{
    private double _groupMax;
    private long _groupRowNumber;
    private double _overallMax;
    private long _overallRowNumber;

    /// <summary>
    ///     Fires before rendering of this cell.
    ///     Now you have time to manipulate the received object and apply your custom formatting function.
    ///     It can be null.
    /// </summary>
    public Func<object?, string?>? DisplayFormatFormula { get; set; }

    /// <summary>
    ///     Returns current groups' aggregate value.
    /// </summary>
    public object GroupValue => _groupMax;

    /// <summary>
    ///     Returns current row's aggregate value without considering the presence of the groups.
    /// </summary>
    public object OverallValue => _overallMax;

    // Public Methods (1) 

    /// <summary>
    ///     Fires after adding a cell to the main table.
    /// </summary>
    /// <param name="cellDataValue">Current cell's data</param>
    /// <param name="isNewGroupStarted">Indicated starting a new group</param>
    public void CellAdded(object? cellDataValue, bool isNewGroupStarted)
    {
        checkNewGroupStarted(isNewGroupStarted);

        _groupRowNumber++;
        _overallRowNumber++;

        var cellValue = Convert.ToDouble(cellDataValue, CultureInfo.InvariantCulture);
        groupMax(cellValue);
        overallMax(cellValue);
    }

    /// <summary>
    ///     A general method which takes a list of data and calculates its corresponding aggregate value.
    ///     It will be used to calculate the aggregate value of each pages individually, with considering the previous pages
    ///     data.
    /// </summary>
    /// <param name="columnCellsSummaryData">List of data</param>
    /// <returns>Aggregate value</returns>
    public object ProcessingBoundary(IList<SummaryCellData>? columnCellsSummaryData)
    {
        if (columnCellsSummaryData is null || columnCellsSummaryData.Count == 0)
        {
            return 0;
        }

        var list = columnCellsSummaryData;
        var cellValue = Convert.ToDouble(list[index: 0].CellData.PropertyValue, CultureInfo.InvariantCulture);
        var max = cellValue;

        foreach (var item in list)
        {
            cellValue = Convert.ToDouble(item.CellData.PropertyValue, CultureInfo.InvariantCulture);

            if (cellValue > max)
            {
                max = cellValue;
            }
        }

        return max;
    }

    // Private Methods (3) 

    private void checkNewGroupStarted(bool newGroupStarted)
    {
        if (newGroupStarted)
        {
            _groupMax = 0;
            _groupRowNumber = 0;
        }
    }

    private void groupMax(double cellValue)
    {
        if (_groupRowNumber == 1 || _groupMax < cellValue)
        {
            _groupMax = cellValue;
        }
    }

    private void overallMax(double cellValue)
    {
        if (_overallRowNumber == 1 || _overallMax < cellValue)
        {
            _overallMax = cellValue;
        }
    }
}
