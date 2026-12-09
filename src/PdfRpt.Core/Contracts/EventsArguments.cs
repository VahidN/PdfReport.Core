using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     PdfRptEvents Args
/// </summary>
public class EventsArguments
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public EventsArguments()
    {
        TableRowDataIdx = new TableRowDataIndexer(this);
        PreviousTableRowDataIdx = new PreviousTableRowDataIndexer(this);
    }

    /// <summary>
    ///     Pdf document's font
    /// </summary>
    public IPdfFont? PdfFont { get; set; }

    /// <summary>
    ///     Defining which properties of MainTableDataSource should be rendered and how.
    /// </summary>
    public IList<ColumnAttributes>? PdfColumnsAttributes { get; set; }

    /// <summary>
    ///     Document settings.
    /// </summary>
    public DocumentPreferences? PageSetup { get; set; }

    /// <summary>
    ///     Pdf Document Object
    /// </summary>
    public required Document PdfDoc { get; set; }

    /// <summary>
    ///     Pdf Writer Object
    /// </summary>
    public required PdfWriter PdfWriter { get; set; }

    /// <summary>
    ///     Cell's info
    /// </summary>
    public CellAttributes? Cell { get; set; }

    /// <summary>
    ///     Main table's cell type
    /// </summary>
    public CellType CellType { get; set; }

    /// <summary>
    ///     Main table's row type
    /// </summary>
    public RowType RowType { get; set; }

    /// <summary>
    ///     Column Number.
    /// </summary>
    public int ColumnNumber { get; set; }

    /// <summary>
    ///     PDF file stream
    /// </summary>
    public Stream? PdfStreamOutput { get; set; }

    /// <summary>
    ///     Summary Data
    /// </summary>
    public IList<SummaryCellData>? ColumnCellsSummaryData { get; set; }

    /// <summary>
    ///     Main table.
    /// </summary>
    public PdfGrid? Table { get; set; }

    /// <summary>
    ///     Current row's data.
    /// </summary>
    public IList<CellData>? TableRowData { get; set; }

    /// <summary>
    ///     Current row's data indexed Property.
    /// </summary>
    public TableRowDataIndexer TableRowDataIdx { get; set; }

    /// <summary>
    ///     Previous row's data.
    /// </summary>
    public IList<CellData>? PreviousTableRowData { get; set; }

    /// <summary>
    ///     Previous row's data indexed Property.
    /// </summary>
    public PreviousTableRowDataIndexer PreviousTableRowDataIdx { get; set; }

    /// <summary>
    ///     Returns the Overall Aggregate Value of the specified property.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="expression">the specified property</param>
    /// <param name="nullValue">An optional nullValue of the expected object.</param>
    /// <returns></returns>
    public string LastOverallAggregateValueOf<TEntity>(Expression<Func<TEntity, object?>> expression,
        string nullValue = "0")
    {
        var propertyName = PropertyHelper.Name(expression);

        return LastOverallAggregateValueOf(propertyName, nullValue);
    }

    /// <summary>
    ///     Returns the Overall Aggregate Value of the specified property.
    /// </summary>
    /// <param name="propertyName">the specified property</param>
    /// <param name="nullValue">An optional nullValue of the expected object.</param>
    /// <returns></returns>
    public string LastOverallAggregateValueOf(string propertyName, string nullValue = "0")
    {
        var data = ColumnCellsSummaryData
            ?.Where(x => x.CellData.PropertyName.Equals(propertyName, StringComparison.Ordinal))
            .OrderByDescending(x => x.OverallRowNumber)
            .FirstOrDefault();

        return data is null ? nullValue : data.OverallAggregateValue.ToSafeString(nullValue);
    }

    /// <summary>
    ///     Returns the Overall Aggregate Value of the specified property.
    /// </summary>
    /// <param name="propertyName">the specified property</param>
    /// <returns></returns>
    public object? LastOverallAggregateValue(string propertyName)
    {
        var data = ColumnCellsSummaryData
            ?.Where(x => x.CellData.PropertyName.Equals(propertyName, StringComparison.Ordinal))
            .OrderByDescending(x => x.OverallRowNumber)
            .FirstOrDefault();

        return data?.OverallAggregateValue;
    }

    /// <summary>
    ///     Returns the Overall Aggregate Value of the specified property.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="expression">the specified property</param>
    /// <returns></returns>
    public object? LastOverallAggregateValue<TEntity>(Expression<Func<TEntity, object?>> expression)
    {
        var propertyName = PropertyHelper.Name(expression);

        return LastOverallAggregateValue(propertyName);
    }

    /// <summary>
    ///     Acts as an indexer for the PreviousTableRowData property.
    /// </summary>
    public class PreviousTableRowDataIndexer
    {
        private readonly EventsArguments _owner;

        /// <summary>
        ///     ctor.
        /// </summary>
        /// <param name="owner">parent object</param>
        public PreviousTableRowDataIndexer(EventsArguments owner) => _owner = owner;

        /// <summary>
        ///     Previous row's data indexed Property.
        /// </summary>
        /// <param name="propertyName">A property to find</param>
        /// <returns></returns>
        public object? this[string propertyName]
        {
            get => _owner.PreviousTableRowData?.GetValueOf(propertyName);
            set => _owner.PreviousTableRowData?.SetValueOf(propertyName, value);
        }

        /// <summary>
        ///     Length of the PreviousTableRowData.
        /// </summary>
        public int Length => _owner.PreviousTableRowData?.Count ?? 0;
    }

    /// <summary>
    ///     Acts as an indexer for the TableRowData property.
    /// </summary>
    public class TableRowDataIndexer
    {
        private readonly EventsArguments _owner;

        /// <summary>
        ///     ctor.
        /// </summary>
        /// <param name="owner">parent object</param>
        public TableRowDataIndexer(EventsArguments owner) => _owner = owner;

        /// <summary>
        ///     Current row's data indexed Property.
        /// </summary>
        /// <param name="propertyName">A property to find</param>
        /// <returns></returns>
        public object? this[string propertyName]
        {
            get => _owner.TableRowData?.GetValueOf(propertyName);
            set => _owner.TableRowData?.SetValueOf(propertyName, value);
        }

        /// <summary>
        ///     Length of the TableRowData.
        /// </summary>
        public int Length => _owner.TableRowData?.Count ?? 0;
    }
}
