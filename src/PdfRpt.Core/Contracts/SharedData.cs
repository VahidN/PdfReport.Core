using iTextSharp.text;
using iTextSharp.text.pdf;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     A class to hold shared info between rendering classes.
/// </summary>
public class SharedData
{
    public PdfGrid? MainTable { get; set; }

    public PdfGrid? MainGroupTable { get; set; }

    /// <summary>
    ///     Summary cells data list
    /// </summary>
    public IList<SummaryCellData> ColumnCellsSummaryData { get; set; } = [];

    /// <summary>
    ///     Final summary cells data list, after applying aggregate functions
    /// </summary>
    public IList<CellRowData> ColumnCellsFinalSummaryData { get; set; } = [];

    /// <summary>
    ///     List of properties of the defined group
    /// </summary>
    public required IList<string?> GroupByProperties { get; set; }

    /// <summary>
    ///     Indicates grouping is enabled or not
    /// </summary>
    public bool IsGroupingEnabled { get; set; }

    /// <summary>
    ///     Pages and groups summary values settings.
    /// </summary>
    public SummaryCellSettings? SummarySettings { get; set; }

    /// <summary>
    ///     Document settings.
    /// </summary>
    public required DocumentPreferences PageSetup { get; set; }

    /// <summary>
    ///     Defining which properties of MainTableDataSource should be rendered and how.
    /// </summary>
    public required IList<ColumnAttributes> PdfColumnsAttributes { get; set; }

    /// <summary>
    ///     None filtered version of PdfColumnsAttributes
    /// </summary>
    public IList<ColumnAttributes>? OriginalPdfColumnsAttributes { get; set; }

    /// <summary>
    ///     PDF Document
    /// </summary>
    public required Document PdfDoc { get; set; }

    /// <summary>
    ///     Pdf document's font
    /// </summary>
    public required IPdfFont PdfFont { get; set; }

    /// <summary>
    ///     Defines dynamic headers of pages and individual groups.
    /// </summary>
    public IPageHeader? Header { get; set; }

    /// <summary>
    ///     PdfWriter object
    /// </summary>
    public required PdfWriter PdfWriter { get; set; }

    /// <summary>
    ///     Main table's cells and rows events
    /// </summary>
    public Events? MainTableEvents { get; set; }

    /// <summary>
    ///     Main table's template
    /// </summary>
    public ITableTemplate? Template { get; set; }

    /// <summary>
    ///     Is wrapping main table in multiple columns enabled?
    /// </summary>
    public bool ShouldWrapTablesInColumns { get; set; }

    /// <summary>
    ///     Main table's data source. The data to render.
    /// </summary>
    public IDataSource? MainTableDataSource { get; set; }

    /// <summary>
    ///     Number of columns.
    /// </summary>
    public int ColumnsCount { get; set; }

    /// <summary>
    ///     Returns ordered list of MainTable's columns widths.
    /// </summary>
    /// <returns>Columns Widths</returns>
    public float[] ColumnsWidths => PageSetup.PagePreferences.RunDirection == PdfRunDirection.LeftToRight
        ? [.. PdfColumnsAttributes.OrderBy(x => x.Order).Select(x => x.Width)]
        : [.. PdfColumnsAttributes.OrderBy(x => x.Order).Select(x => x.Width).Reverse()];

    /// <summary>
    ///     If TableType is set to HorizontalStackPanel, HorizontalStackPanelColumnsPerRow will define the
    ///     number of columns per row.
    /// </summary>
    public int HorizontalStackPanelColumnsPerRow
    {
        get
        {
            if (PageSetup.MainTablePreferences.HorizontalStackPanelPreferences is null)
            {
                return 0;
            }

            return PageSetup.MainTablePreferences.HorizontalStackPanelPreferences.ColumnsPerRow;
        }
    }

    /// <summary>
    ///     Determines whether MainTable is a HorizontalStackPanel or not.
    /// </summary>
    public bool IsMainTableHorizontalStackPanel
        => PageSetup.MainTablePreferences.TableType == TableType.HorizontalStackPanel &&
           HorizontalStackPanelColumnsPerRow > 0;

    /// <summary>
    ///     Do we have a row number column?
    /// </summary>
    public bool HasTableRowNumberColumn => PdfColumnsAttributes.Any(x => x.IsRowNumber);

    /// <summary>
    ///     Holds Extra Header Rows Value.
    /// </summary>
    public int ExtraHeaderRows { get; set; }
}
