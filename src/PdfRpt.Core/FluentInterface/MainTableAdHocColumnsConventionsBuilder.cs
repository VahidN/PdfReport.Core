using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Conventions Builder Class.
/// </summary>
public class MainTableAdHocColumnsConventionsBuilder
{
    /// <summary>
    ///     Gets the AdHoc Columns Conventions
    /// </summary>
    internal AdHocColumnsConventions PdfRptAdHocColumnsConventions { get; } = new();

    /// <summary>
    ///     Sets the visibility of auto generated row # column.
    /// </summary>
    public void ShowRowNumberColumn(bool show) => PdfRptAdHocColumnsConventions.ShowRowNumberColumn = show;

    /// <summary>
    ///     Sets the caption of auto generated row # column.
    /// </summary>
    public void RowNumberColumnCaption(string caption)
        => PdfRptAdHocColumnsConventions.RowNumberColumnCaption = caption;

    /// <summary>
    ///     Here you can control how cells should be rendered based on their specific data types.
    /// </summary>
    public void AddTypeDisplayFormatFormula(Type type, Func<object?, string?> func)
    {
        PdfRptAdHocColumnsConventions.TypesDisplayFormatFormulas ??= new Dictionary<Type, Func<object?, string?>>();

        PdfRptAdHocColumnsConventions.TypesDisplayFormatFormulas.Add(type, func);
    }

    /// <summary>
    ///     Here you can control how cells should be rendered based on their column names.
    ///     ColumnNamesDisplayFormatFormulas has higher priority.
    /// </summary>
    public void AddColumnDisplayFormatFormula(string name, Func<object?, string?> func)
    {
        PdfRptAdHocColumnsConventions.ColumnNamesDisplayFormatFormulas ??=
            new Dictionary<string, Func<object?, string?>>();

        PdfRptAdHocColumnsConventions.ColumnNamesDisplayFormatFormulas.Add(name, func);
    }

    /// <summary>
    ///     Custom template of the in use property, controls how and what should be rendered in each cell of this column.
    ///     It can be null.
    ///     If you don't set it, new DisplayAsText() template will be used automatically.
    ///     ColumnNamesItemsTemplates has higher priority.
    /// </summary>
    public void AddTypeColumnItemsTemplate(Type type, IColumnItemsTemplate template)
        => (PdfRptAdHocColumnsConventions.TypesColumnItemsTemplates ??= new Dictionary<Type, IColumnItemsTemplate>())
            .Add(type, template);

    /// <summary>
    ///     Custom template of the in use property, controls how and what should be rendered based on their column names in
    ///     each cell of this column.
    ///     It can be null.
    ///     If you don't set it, new DisplayAsText() template will be used automatically.
    /// </summary>
    public void AddColumnItemsTemplate(string name, IColumnItemsTemplate template)
        => (PdfRptAdHocColumnsConventions.ColumnNamesItemsTemplates ??= new Dictionary<string, IColumnItemsTemplate>())
            .Add(name, template);

    /// <summary>
    ///     Here you can assign an AggregateFunction to the specific data type.
    ///     ColumnNamesAggregateFunctions has higher priority.
    /// </summary>
    public void AddTypeAggregateFunction(Type type, IAggregateFunction func)
        => (PdfRptAdHocColumnsConventions.TypesAggregateFunctions ??= new Dictionary<Type, IAggregateFunction>())
            .Add(type, func);

    /// <summary>
    ///     Here you can assign an AggregateFunction to the specific column name.
    /// </summary>
    public void AddColumnAggregateFunction(string name, IAggregateFunction func)
        => (PdfRptAdHocColumnsConventions.ColumnNamesAggregateFunctions ??=
            new Dictionary<string, IAggregateFunction>()).Add(name, func);

    /// <summary>
    ///     List of column names that you want to show when you are using StronglyTypedList as MainTableDataSource.
    ///     Leave it empty to show all columns.
    /// </summary>
    public void VisibleColumnNames(IList<string> visibleColumnNames)
        => PdfRptAdHocColumnsConventions.VisibleColumnNames = visibleColumnNames;
}
