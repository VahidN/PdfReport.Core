using PdfRpt.Core.ColumnsItemsTemplates;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.PdfTable;

/// <summary>
///     Here you can control how cells should be rendered based on their specific data types.
/// </summary>
public class AdHocPdfColumnDefinitions
{
    private readonly IDataSource _bodyDataSource;
    private readonly AdHocColumnsConventions _conventions;

    /// <summary>
    ///     Here you can control how cells should be rendered based on their specific data types.
    /// </summary>
    /// <param name="bodyDataSource">PdfRpt's DataSource Contract</param>
    /// <param name="conventions">Here you can control how cells should be rendered based on their specific data types.</param>
    public AdHocPdfColumnDefinitions(IDataSource bodyDataSource, AdHocColumnsConventions conventions)
    {
        _bodyDataSource = bodyDataSource;
        _conventions = conventions;
    }

    // Public Methods (1)

    /// <summary>
    ///     Creates PdfColumnDefinitions list based on the PdfRptAdHocColumnsConventions
    /// </summary>
    /// <returns>PdfColumnDefinitions list</returns>
    public IList<ColumnAttributes> CreatePdfColumnDefinitions()
    {
        var result = new List<ColumnAttributes>();

        if (_bodyDataSource?.Rows().Any() != true)
        {
            result.Add(getRowNoCol());

            return result;
        }

        tryShowRowNumberColumn(result);

        var firstRowCells = _bodyDataSource.Rows().FirstOrDefault();

        if (firstRowCells is null)
        {
            result.Add(getRowNoCol());

            return result;
        }

        var order = 2;

        foreach (var cellData in firstRowCells)
        {
            var type = cellData.PropertyType;

#if NET40
            if (type != null && type.BaseType == typeof(MulticastDelegate))
#else
            if (type != null && type.GetTypeInfo().BaseType == typeof(MulticastDelegate))
#endif
            {
                continue;
            }

            var itemsTemplate = getColumnItemsTemplate(cellData.PropertyName, type);

            itemsTemplate.BasicProperties ??= new CellBasicProperties();

            setDisplayFormatFormula(cellData.PropertyName, type, itemsTemplate);

            var colDef = new ColumnAttributes
            {
                HeaderCell = new HeadingCell
                {
                    Caption = cellData.PropertyName
                },
                ColumnItemsTemplate = itemsTemplate,
                Width = 1,
                PropertyName = cellData.PropertyName,
                IsVisible = true,
                Order = order++,
                CellsHorizontalAlignment = HorizontalAlignment.Center
            };

            setAggregateFunc(cellData.PropertyName, colDef, type);

            result.Add(colDef);
        }

        if (result.Count == 0)
        {
            result.Add(getRowNoCol());
        }

        return result;
    }

    // Private Methods

    private static ColumnAttributes getRowNoCol()
        => new()
        {
            HeaderCell = new HeadingCell
            {
                Caption = "No."
            },
            ColumnItemsTemplate = new TextBlockField(),
            Width = 1,
            PropertyName = "_Row_No.",
            IsVisible = true,
            CellsHorizontalAlignment = HorizontalAlignment.Center,
            Order = 1,
            IsRowNumber = true
        };

    private void setAggregateFunc(string columnName, ColumnAttributes colDef, Type? type)
    {
        if (setColumnAggregateFunc(columnName, colDef))
        {
            return;
        }

        if (_conventions?.TypesAggregateFunctions is null || type == null)
        {
            return;
        }

        var func = _conventions.TypesAggregateFunctions.FirstOrDefault(x => x.Key == type);

        if (func.Value is not null)
        {
            colDef.AggregateFunction = func.Value;
        }
    }

    private bool setColumnAggregateFunc(string columnName, ColumnAttributes colDef)
    {
        if (_conventions?.ColumnNamesAggregateFunctions is null)
        {
            return false;
        }

        var func = _conventions.ColumnNamesAggregateFunctions.FirstOrDefault(x => x.Key == columnName);

        if (func.Value is null)
        {
            return false;
        }

        colDef.AggregateFunction = func.Value;

        return true;
    }

    private IColumnItemsTemplate getColumnItemsTemplate(string columnName, Type? type)
    {
        var colTemplate = getColumnNameItemsTemplate(columnName);

        if (colTemplate is not null)
        {
            return colTemplate;
        }

        if (_conventions?.TypesColumnItemsTemplates is null || type == null)
        {
            return new TextBlockField();
        }

        var itemsTemplate = _conventions.TypesColumnItemsTemplates.FirstOrDefault(x => x.Key == type);

        return itemsTemplate.Value ?? new TextBlockField();
    }

    private IColumnItemsTemplate? getColumnNameItemsTemplate(string columnName)
    {
        if (_conventions?.ColumnNamesItemsTemplates is null)
        {
            return null;
        }

        var itemsTemplate = _conventions.ColumnNamesItemsTemplates.FirstOrDefault(x => x.Key == columnName);

        if (itemsTemplate.Value is null)
        {
            return null;
        }

        return itemsTemplate.Value;
    }

    private void setDisplayFormatFormula(string columnName, Type? type, IColumnItemsTemplate template)
    {
        if (setColumnsDisplayFormatFormula(columnName, template))
        {
            return;
        }

        if (_conventions?.TypesDisplayFormatFormulas is null || type == null)
        {
            return;
        }

        var displayFormatFormula = _conventions.TypesDisplayFormatFormulas.FirstOrDefault(x => x.Key == type);
        template.BasicProperties?.DisplayFormatFormula = displayFormatFormula.Value;
    }

    private bool setColumnsDisplayFormatFormula(string columnName, IColumnItemsTemplate template)
    {
        if (_conventions?.ColumnNamesDisplayFormatFormulas is null)
        {
            return false;
        }

        var displayFormatFormula =
            _conventions.ColumnNamesDisplayFormatFormulas.FirstOrDefault(x => x.Key == columnName);

        if (displayFormatFormula.Value is null)
        {
            return false;
        }

        template.BasicProperties?.DisplayFormatFormula = displayFormatFormula.Value;

        return true;
    }

    private void tryShowRowNumberColumn(List<ColumnAttributes> result)
    {
        if (_conventions is null)
        {
            return;
        }

        if (!_conventions.ShowRowNumberColumn)
        {
            return;
        }

        var colDef = getRowNoCol();

        if (!string.IsNullOrEmpty(_conventions.RowNumberColumnCaption))
        {
            colDef.HeaderCell?.Caption = _conventions.RowNumberColumnCaption;
        }

        result.Add(colDef);
    }
}
