using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Inject Custom Rows Builder Class.
/// </summary>
public class InjectCustomRowsBuilder
{
    /// <summary>
    ///     List of the new rows.
    /// </summary>
    internal IList<IList<CellData>> Rows { get; } = new List<IList<CellData>>();

    /// <summary>
    ///     Available data
    /// </summary>
    public EventsArguments? EventsArgs { get; set; }

    /// <summary>
    ///     Custom Rows Builder
    /// </summary>
    /// <param name="customRowsBuilder"></param>
    public void AddRow(Action<CustomRowsBuilder> customRowsBuilder)
    {
        if (customRowsBuilder is null)
        {
            throw new ArgumentNullException(nameof(customRowsBuilder));
        }

        var builder = new CustomRowsBuilder
        {
            EventsArgs = EventsArgs
        };

        customRowsBuilder(builder);
        Rows.Add(builder.RowCells);
    }
}
