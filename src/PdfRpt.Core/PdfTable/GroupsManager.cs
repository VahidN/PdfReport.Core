using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.PdfTable;

/// <summary>
///     Groups rendering helper class
/// </summary>
public class GroupsManager
{
    private readonly IDictionary<string, object?> _currentRowValues;
    private int _groupNumber;

    /// <summary>
    ///     Groups rendering helper class
    /// </summary>
    public GroupsManager() => _currentRowValues = new Dictionary<string, object?>();

    /// <summary>
    ///     Holds shared info between rendering classes.
    /// </summary>
    public required SharedData SharedData { get; set; }

    /// <summary>
    ///     Holds last result of the actual rendering engine of iTextSharp during its processes.
    /// </summary>
    public required LastRenderedRowData CurrentRowInfoData { get; set; }

    /// <summary>
    ///     Initializes the MainTable's settings
    /// </summary>
    public required InitTable InitTable { get; set; }

    /// <summary>
    ///     It will be the container of all groups' tables to enable wrapping them in multiple columns
    /// </summary>
    public PdfGrid? MainGroupTable { get; set; }

    /// <summary>
    ///     Helps rendering of different rows of the MainTable
    /// </summary>
    public required RowsManager RowsManager { get; set; }

    /// <summary>
    ///     MainTable of the PdfRpt
    /// </summary>
    public required PdfGrid MainTable { get; set; }

    /// <summary>
    ///     Helps rendering MainTable's cells
    /// </summary>
    public required TableCellHelper TableCellHelper { get; set; }

    private float spacingBeforeAllGroupsSummary
    {
        get
        {
            if (SharedData.PageSetup.GroupsPreferences is null)
            {
                return 15f;
            }

            return SharedData.PageSetup.GroupsPreferences.SpacingBeforeAllGroupsSummary;
        }
    }

    private float spacingAfterAllGroupsSummary
    {
        get
        {
            if (SharedData.PageSetup.GroupsPreferences is null)
            {
                return 0f;
            }

            return SharedData.PageSetup.GroupsPreferences.SpacingAfterAllGroupsSummary;
        }
    }

    private bool showAllGroupsSummaryRow
    {
        get
        {
            if (SharedData.PageSetup.GroupsPreferences is null)
            {
                return true;
            }

            return SharedData.PageSetup.GroupsPreferences.ShowAllGroupsSummaryRow;
        }
    }

    // Public Methods (3)

    /// <summary>
    ///     Creates a new summary row table to display summary of the all of the available groups
    /// </summary>
    public void AddAllGroupsSummary()
    {
        if (!SharedData.IsGroupingEnabled)
        {
            return;
        }

        if (SharedData.SummarySettings is null)
        {
            return;
        }

        if (!SharedData.SummarySettings.OverallSummarySettings.ShowOnEachPage &&
            !SharedData.SummarySettings.PreviousPageSummarySettings.ShowOnEachPage)
        {
            return;
        }

        if (SharedData.PageSetup.PagePreferences.RunDirection is null)
        {
            SharedData.PageSetup.PagePreferences.RunDirection = PdfRunDirection.LeftToRight;
        }

        var mainTableAbsoluteWidths = MainTable.AbsoluteWidths;
        var len = SharedData.ColumnsWidths.Length;

        if (SharedData.IsMainTableHorizontalStackPanel)
        {
            len = SharedData.HorizontalStackPanelColumnsPerRow;
        }

        MainTable = new PdfGrid(len)
        {
            RunDirection = (int)SharedData.PageSetup.PagePreferences.RunDirection,
            WidthPercentage = SharedData.PageSetup.MainTablePreferences.WidthPercentage,
            HeadersInEvent = true,
            HeaderRows = 0,
            FooterRows = 1,
            SkipFirstHeader = true,
            SplitLate = SharedData.PageSetup.MainTablePreferences.SplitLate,
            SpacingAfter = spacingAfterAllGroupsSummary,
            SpacingBefore = spacingBeforeAllGroupsSummary,
            KeepTogether = SharedData.PageSetup.MainTablePreferences.KeepTogether,
            SplitRows = SharedData.PageSetup.MainTablePreferences.SplitRows
        };

        setSetTotalWidths(mainTableAbsoluteWidths);

        TableCellHelper = new TableCellHelper
        {
            SharedData = SharedData,
            MainTable = MainTable,
            ShowAllGroupsSummaryRow = showAllGroupsSummaryRow,
            CurrentRowInfoData = CurrentRowInfoData
        };

        RowsManager.MainTable = MainTable;
        RowsManager.TableCellHelper = TableCellHelper;

        if (showAllGroupsSummaryRow)
        {
            RowsManager.AddFooterRow(RowType.AllGroupsSummaryRow);
        }

        MainTable.ElementComplete = true; //print footer

        if (SharedData.ShouldWrapTablesInColumns)
        {
            if (MainGroupTable is null)
            {
                throw new InvalidOperationException(message: "MainGroupTable is null");
            }

            MainGroupTable.AddCell(new PdfPCell(MainTable)
            {
                Border = 0
            });
        }
        else
        {
            MainTable.SpacingAfter += MainTable.HeaderHeight + 2.5f;
            SharedData.PdfDoc.Add(MainTable);
        }
    }

    private void setSetTotalWidths(float[] mainTableAbsoluteWidths)
    {
        if (SharedData.PageSetup.MainTablePreferences.TableType != TableType.NormalTable)
        {
            return;
        }

        if (mainTableAbsoluteWidths.Any(x => x > 0))
        {
            MainTable.SetTotalWidth(mainTableAbsoluteWidths);
        }
        else
        {
            MainTable.SetWidths(SharedData.ColumnsWidths);
        }
    }

    private void tryFitToContent()
    {
        if (SharedData.PageSetup.MainTablePreferences.ColumnsWidthsType != TableColumnWidthType.FitToContent)
        {
            return;
        }

        MainTable.AutoResizeTableColumns();
    }

    /// <summary>
    ///     Should we start a new group based on the current row's data?
    /// </summary>
    /// <param name="rowCellsData">Current row's data</param>
    /// <returns>true/false</returns>
    public bool ShouldStartNewGroup(IList<CellData> rowCellsData)
    {
        if (!SharedData.IsGroupingEnabled)
        {
            return false;
        }

        if (CurrentRowInfoData.LastOverallDataRowNumber == 1)
        {
            updateLastRowValues(rowCellsData);

            return true;
        }

        foreach (var property in SharedData.GroupByProperties)
        {
            if (property is null)
            {
                continue;
            }

            var currentCellValue = getCurrentCellValue(rowCellsData, property);

            if (_currentRowValues.TryGetValue(property, out var lastRowCellValue))
            {
                if (!areEqual(lastRowCellValue, currentCellValue, property))
                {
                    _currentRowValues.Clear();
                    updateLastRowValues(rowCellsData);

                    return true;
                }
            }
            else
            {
                _currentRowValues.Add(new KeyValuePair<string, object?>(property, currentCellValue));
            }
        }

        return false;
    }

    /// <summary>
    ///     Starts a new group by creating a new table and initializing its properties.
    /// </summary>
    /// <param name="groupHeaderRowCellsData">New group's header row data</param>
    /// <param name="shouldCheckOneGroupPerPage">Do we need a new page again?</param>
    public void StartNewGroup(IEnumerable<CellData> groupHeaderRowCellsData, bool shouldCheckOneGroupPerPage)
    {
        MainTable.ElementComplete = true; //print the last footer
        var hasRows = MainTable.Rows.Count > 0;

        if (hasRows)
        {
            if (SharedData.ShouldWrapTablesInColumns)
            {
                if (MainGroupTable is null)
                {
                    throw new InvalidOperationException(message: "MainGroupTable is null");
                }

                MainGroupTable.AddCell(new PdfPCell(MainTable)
                {
                    Border = 0
                });
            }
            else
            {
                MainTable.SpacingAfter += MainTable.HeaderHeight + 2.5f;
                tryFitToContent();
                SharedData.PdfDoc.Add(MainTable);
                MainTable.DeleteBodyRows();
            }
        }

        if (SharedData.MainTableEvents is not null && _groupNumber > 0)
        {
            SharedData.MainTableEvents.GroupAdded(new EventsArguments
            {
                PdfDoc = SharedData.PdfDoc,
                PdfWriter = SharedData.PdfWriter,
                Table = MainGroupTable,
                ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
                PreviousTableRowData = CurrentRowInfoData.PreviousTableRowData,
                PageSetup = SharedData.PageSetup,
                PdfFont = SharedData.PdfFont,
                PdfColumnsAttributes = SharedData.PdfColumnsAttributes
            });
        }

        _groupNumber++;

        if (shouldCheckOneGroupPerPage)
        {
            showOneGroupPerPage();
        }

        renderGroupHeader(groupHeaderRowCellsData);
        initMainTable();
        repeatCustomGroupHeader(groupHeaderRowCellsData);
        RowsManager.TableInitAddHeaderAndFooter();
        reset();
    }

    // Private Methods

    private void showOneGroupPerPage()
    {
        if (CurrentRowInfoData.LastGroupNumber == 0)
        {
            return;
        }

        if (SharedData.PageSetup.GroupsPreferences?.ShowOneGroupPerPage != true)
        {
            return;
        }

        SharedData.PdfDoc.NewPage();
    }

    private static object? getCurrentCellValue(IEnumerable<CellData> row, string? property)
    {
        var cellValue = row.FirstOrDefault(x => string.Equals(x.PropertyName, property, StringComparison.Ordinal)) ??
                        throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                            format: "Please include {0} property in PdfColumnsDefinitions too.", property));

        return cellValue.PropertyValue;
    }

    private void initMainTable()
    {
        createMainTable();
        initTableCellHelper();
        initRowsManager();
    }

    private void createMainTable()
    {
        InitTable.CreateMainTable();
        MainTable = InitTable.MainTable ?? throw new InvalidOperationException(message: "MainTable is null");
    }

    private void initRowsManager()
    {
        RowsManager.MainTable = MainTable;
        RowsManager.TableCellHelper = TableCellHelper;
    }

    private void initTableCellHelper()
        => TableCellHelper = InitTable.TableCellHelper ??
                             throw new InvalidOperationException(message: "TableCellHelper is null");

    private bool areEqual(object? lastRowCellValue, object? currentCellValue, string property)
    {
        var cell = SharedData.OriginalPdfColumnsAttributes?.FirstOrDefault(x => x.PropertyName == property);

        if (cell is null)
        {
            var propertiesList = SharedData.OriginalPdfColumnsAttributes?.Select(x => x.PropertyName)
                .Aggregate((p1, p2) => $"{p1}, {p2}");

            throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                format: "[{0}] not found in PdfColumnsDefinitions. Available properties list: {1}", property,
                propertiesList));
        }

        if (cell.IncludedGroupFieldEqualityComparer is null)
        {
            throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                format: "Please implement IncludedGroupFieldEqualityComparer of [{0}] property.", property));
        }

        return cell.IncludedGroupFieldEqualityComparer.Invoke(lastRowCellValue, currentCellValue);
    }

    private void renderGroupHeader(IEnumerable<CellData> row)
    {
        applySpacingThreshold();

        var groupHeader = getGroupHeader(row);

        if (groupHeader is null)
        {
            return;
        }

        if (SharedData.ShouldWrapTablesInColumns)
        {
            if (MainGroupTable is null)
            {
                throw new InvalidOperationException(message: "MainGroupTable is null");
            }

            MainGroupTable.AddCell(new PdfPCell(groupHeader)
            {
                Border = 0
            });
        }
        else
        {
            SharedData.PdfDoc.Add(groupHeader);
        }
    }

    private void repeatCustomGroupHeader(IEnumerable<CellData> row)
    {
        if (SharedData.PageSetup.GroupsPreferences?.RepeatGroupHeaderRowPerPage != true)
        {
            return;
        }

        var groupHeader = getGroupHeader(row);

        if (groupHeader is null)
        {
            return;
        }

        var cell = new PdfPCell(groupHeader)
        {
            Border = 0,
            Colspan = SharedData.ColumnsCount
        };

        MainTable.AddCell(cell);
    }

    private PdfGrid? getGroupHeader(IEnumerable<CellData> row)
    {
        if (SharedData.ColumnCellsSummaryData is null)
        {
            throw new InvalidOperationException(message: "ColumnCellsSummaryData is null");
        }

        return SharedData.Header?.RenderingGroupHeader(SharedData.PdfDoc, SharedData.PdfWriter, [.. row],
            SharedData.ColumnCellsSummaryData);
    }

    private void applySpacingThreshold()
    {
        if (SharedData.PageSetup.GroupsPreferences is null)
        {
            return;
        }

        var threshold = SharedData.PageSetup.GroupsPreferences.NewGroupAvailableSpacingThreshold;

        if (threshold.ApproxEquals(f2: 0))
        {
            return;
        }

        var currentVerticalPosition = SharedData.PdfWriter.GetVerticalPosition(ensureNewLine: true);

        if (currentVerticalPosition < threshold)
        {
            SharedData.PdfDoc.NewPage();
        }
    }

    private void reset()
    {
        CurrentRowInfoData.LastGroupRowNumber = 1;
        CurrentRowInfoData.IsNewGroupStarted = true;
        CurrentRowInfoData.LastGroupNumber++;
    }

    private void updateLastRowValues(IList<CellData> row)
    {
        foreach (var property in SharedData.GroupByProperties)
        {
            if (property is null)
            {
                continue;
            }

            var currentCellValue = getCurrentCellValue(row, property);
            _currentRowValues.Add(new KeyValuePair<string, object?>(property, currentCellValue));
        }
    }

    /// <summary>
    ///     Applies ShowGroupingPropertiesInAllRows if it's necessary.
    /// </summary>
    /// <param name="rowData">row's data</param>
    public void ModifyRowData(IList<CellData> rowData)
    {
        if (rowData is null)
        {
            throw new ArgumentNullException(nameof(rowData));
        }

        if (!SharedData.IsGroupingEnabled)
        {
            return;
        }

        if (SharedData.PageSetup.GroupsPreferences is null)
        {
            return;
        }

        if (SharedData.PageSetup.GroupsPreferences.GroupType != GroupType.IncludeGroupingColumns)
        {
            return;
        }

        if (SharedData.PageSetup.GroupsPreferences.ShowGroupingPropertiesInAllRows)
        {
            return;
        }

        if (CurrentRowInfoData.LastGroupRowNumber == 1)
        {
            return;
        }

        var groupByProperties = SharedData.PdfColumnsAttributes.Where(x => x.IncludeInGrouping).ToList();

        foreach (var cell in rowData)
        {
            foreach (var property in groupByProperties.Where(x => x.PropertyName == cell.PropertyName).ToList())
            {
                if (property.PropertyIndex >= 0)
                {
                    if (property.PropertyIndex == cell.PropertyIndex && property.PropertyName == cell.PropertyName)
                    {
                        cell.PropertyValue = "";
                        cell.FormattedValue = "";
                    }
                }
                else if (string.Equals(property.PropertyName, cell.PropertyName, StringComparison.Ordinal))
                {
                    cell.PropertyValue = "";
                    cell.FormattedValue = "";
                }
            }
        }
    }
}
