using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FunctionalTests.AggregateFunctions;

public class WorkedHoursSum : IAggregateFunction
{
    private int _groupSum;
    private int _overallSum;

    /// <summary>
    ///     Fires before rendering of this cell.
    ///     Now you have time to manipulate the received object and apply your custom formatting function.
    ///     It can be null.
    /// </summary>
    public Func<object?, string?>? DisplayFormatFormula { get; set; }

    /// <summary>
    ///     Returns current groups' aggregate value.
    /// </summary>
    public object GroupValue => minToString(_groupSum);

    /// <summary>
    ///     Returns current row's aggregate value without considering the presence of the groups.
    /// </summary>
    public object OverallValue => minToString(_overallSum);

    // Public Methods (1)

    /// <summary>
    ///     Fires after adding a cell to the main table.
    /// </summary>
    /// <param name="cellDataValue">Current cell's data</param>
    /// <param name="isNewGroupStarted">Indicated starting a new group</param>
    public void CellAdded(object? cellDataValue, bool isNewGroupStarted)
    {
        checkNewGroupStarted(isNewGroupStarted);

        if (cellDataValue is null)
        {
            return;
        }

        var cellValue = Invariant($"{cellDataValue}");
        var parts = cellValue.Split(separator: ':');

        var min = (int.Parse(parts[0], CultureInfo.InvariantCulture) * 60) +
                  int.Parse(parts[1], CultureInfo.InvariantCulture);

        _groupSum += min;
        _overallSum += min;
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
        if (columnCellsSummaryData is null || columnCellsSummaryData.Count is 0)
        {
            return 0;
        }

        var list = columnCellsSummaryData;

        var sum = 0;

        foreach (var item in list)
        {
            if (item.CellData.PropertyValue is null)
            {
                continue;
            }

            var parts = Invariant($"{item.CellData.PropertyValue}").Split(separator: ':');

            var min = (int.Parse(parts[0], CultureInfo.InvariantCulture) * 60) +
                      int.Parse(parts[1], CultureInfo.InvariantCulture);

            sum += min;
        }

        return minToString(sum);
    }

    // Private Methods (1)

    private void checkNewGroupStarted(bool newGroupStarted)
    {
        if (newGroupStarted)
        {
            _groupSum = 0;
        }
    }

    private static string minToString(int min)
    {
        var hours = min / 60;
        var minutes = min - (hours * 60);

        return string.Create(CultureInfo.InvariantCulture, $"{hours:00}:{minutes:00}");
    }
}
