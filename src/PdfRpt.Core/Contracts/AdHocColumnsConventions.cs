namespace PdfRpt.Core.Contracts;

/// <summary>
///     If you don't set PdfColumnsDefinitions, list of the main table's columns will be extracted from MainTableDataSource
///     automatically.
///     Here you can control how cells should be rendered based on their specific data types.
/// </summary>
public class AdHocColumnsConventions
{
    /// <summary>
    ///     Sets the visibility of auto generated row # column.
    /// </summary>
    public bool ShowRowNumberColumn { get; set; }

    /// <summary>
    ///     Sets the caption of auto generated row # column.
    /// </summary>
    public string? RowNumberColumnCaption { get; set; }

    /// <summary>
    ///     Here you can control how cells should be rendered based on their specific data types.
    /// </summary>
    public IDictionary<Type, Func<object?, string?>>? TypesDisplayFormatFormulas { get; set; }

    /// <summary>
    ///     Here you can control how cells should be rendered based on their column names.
    ///     ColumnNamesDisplayFormatFormulas has higher priority.
    /// </summary>
    public IDictionary<string, Func<object?, string?>>? ColumnNamesDisplayFormatFormulas { get; set; }

    /// <summary>
    ///     Custom template of the in use property, controls how and what should be rendered in each cell of this column.
    ///     It can be null.
    ///     If you don't set it, new DisplayAsText() template will be used automatically.
    ///     ColumnNamesItemsTemplates has higher priority.
    /// </summary>
    public IDictionary<Type, IColumnItemsTemplate>? TypesColumnItemsTemplates { get; set; }

    /// <summary>
    ///     Custom template of the in use property, controls how and what should be rendered based on their column names in
    ///     each cell of this column.
    ///     It can be null.
    ///     If you don't set it, new DisplayAsText() template will be used automatically.
    /// </summary>
    public IDictionary<string, IColumnItemsTemplate>? ColumnNamesItemsTemplates { get; set; }

    /// <summary>
    ///     Here you can assign an AggregateFunction to the specific data type.
    ///     ColumnNamesAggregateFunctions has higher priority.
    /// </summary>
    public IDictionary<Type, IAggregateFunction>? TypesAggregateFunctions { get; set; }

    /// <summary>
    ///     Here you can assign an AggregateFunction to the specific column name.
    /// </summary>
    public IDictionary<string, IAggregateFunction>? ColumnNamesAggregateFunctions { get; set; }

    /// <summary>
    ///     List of column names that you want to show when you are using StronglyTypedList as MainTableDataSource.
    ///     Leave it empty to show all columns.
    /// </summary>
    public IList<string>? VisibleColumnNames { get; set; }
}
