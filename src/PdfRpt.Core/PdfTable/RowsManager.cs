using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.PdfTable;

/// <summary>
///     Helps rendering of different rows of the MainTable
/// </summary>
public class RowsManager
{
    private bool _dataSourceIsEmpty;

    private ExporterManager? _exporterManager;
    private IList<CellData> _previousTableRowData = new List<CellData>();
    private bool _setNumberOfRowsPerPageNeedsNewPage;

    /// <summary>
    ///     Holds shared info between rendering classes.
    /// </summary>
    public required SharedData SharedData { get; set; }

    /// <summary>
    ///     Holds last result of the actual rendering engine of iTextSharp during its processes.
    /// </summary>
    public required LastRenderedRowData CurrentRowInfoData { get; set; }

    /// <summary>
    ///     Groups rendering helper class
    /// </summary>
    public required GroupsManager GroupsManager { get; set; }

    /// <summary>
    ///     It will be the container of all groups' tables to enable wrapping them in multiple columns
    /// </summary>
    public PdfGrid? MainGroupTable { get; set; }

    /// <summary>
    ///     MainTable of the PdfRpt
    /// </summary>
    public required PdfGrid MainTable { get; set; }

    /// <summary>
    ///     Helps rendering main table's cells
    /// </summary>
    public required TableCellHelper TableCellHelper { get; set; }

    // Public Methods (4)

    private int getFirstDefinedAggregateCell()
    {
        int idx;

        for (idx = 0; idx < SharedData.PdfColumnsAttributes.Count; idx++)
        {
            if (SharedData.PdfColumnsAttributes[idx].AggregateFunction is not null)
            {
                break;
            }
        }

        if (idx == 0)
        {
            return 0;
        }

        return idx - 1;
    }

    /// <summary>
    ///     Adds a footer/summary row
    /// </summary>
    /// <param name="pdfRowType"></param>
    public void AddFooterRow(RowType pdfRowType)
    {
        if (SharedData.SummarySettings?.OverallSummarySettings is null ||
            !SharedData.SummarySettings.OverallSummarySettings.ShowOnEachPage)
        {
            return;
        }

        SharedData.MainTableEvents?.RowStarted(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = pdfRowType,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });

        if (SharedData.Template is null)
        {
            throw new InvalidOperationException(message: "SharedData.Template is null");
        }

        for (var columnNumber = 0; columnNumber < SharedData.ColumnsCount; columnNumber++)
        {
            var backgroundColor = SharedData.Template.SummaryRowBackgroundColor ??
                                  throw new InvalidOperationException(message: "SummaryRowBackgroundColor is null");

            var foreColor = SharedData.Template.SummaryRowFontColor;
            var col = SharedData.PdfColumnsAttributes[columnNumber];

            var location = -1;

            switch (SharedData.SummarySettings.OverallSummarySettings.SummaryLocation)
            {
                case SummaryLocation.AtFirstDefinedAggregateCell:
                    if (columnNumber == getFirstDefinedAggregateCell())
                    {
                        location = columnNumber;
                    }

                    break;
                case SummaryLocation.AtRowNumberColumn:
                    if (columnNumber == 0)
                    {
                        location = 0;
                    }

                    break;
                case SummaryLocation.AtSpecifiedLabelColumnProperty:
                    if (SharedData.SummarySettings.OverallSummarySettings.LabelColumnProperty == col.PropertyName)
                    {
                        location = columnNumber;
                    }

                    break;
            }

            if (location != -1)
            {
                TableCellHelper.AddSummaryCell(backgroundColor[index: 0], foreColor, location,
                    CellType.SummaryRowCell, pdfRowType);
            }
            else
            {
                TableCellHelper.AddSummaryCell(backgroundColor[index: 0], foreColor, rawData: null,
                    columnNumber, pdfRowType, CellType.SummaryRowCell);
            }
        }

        SharedData.MainTableEvents?.RowAdded(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = pdfRowType,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });
    }

    /// <summary>
    ///     Adds all main data rows of the MainTable
    /// </summary>
    public void AddMainTableRows()
    {
        if (SharedData.MainTableDataSource?.Rows().Any() != true)
        {
            _dataSourceIsEmpty = true;

            SharedData.MainTableEvents?.DataSourceIsEmpty(new EventsArguments
            {
                PdfDoc = SharedData.PdfDoc,
                PdfWriter = SharedData.PdfWriter,
                ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
                PreviousTableRowData = _previousTableRowData,
                PageSetup = SharedData.PageSetup,
                PdfFont = SharedData.PdfFont,
                Table = MainTable,
                PdfColumnsAttributes = SharedData.PdfColumnsAttributes
            });

            return;
        }

        _exporterManager = new ExporterManager(SharedData);
        _exporterManager.InitExporter();
        printNormalTable();
        printHorizontalStackPanel();
        _exporterManager.CloseExporter();
    }

    private void printHorizontalStackPanel()
    {
        if (SharedData.PageSetup.MainTablePreferences.TableType != TableType.HorizontalStackPanel)
        {
            return;
        }

        var hasTableRowNumberColumn = SharedData.HasTableRowNumberColumn;
        var columnsNumber = SharedData.HorizontalStackPanelColumnsPerRow;

        if (hasTableRowNumberColumn)
        {
            columnsNumber--;
        }

        var itemsToTake = columnsNumber;
        var customRow = new List<CellData>();

        var dataSource = SharedData.MainTableDataSource ??
                         throw new InvalidOperationException(message: "MainTableDataSource is null");

        foreach (var row in dataSource.Rows())
        {
            if (row is null)
            {
                continue;
            }

            var rowObjectColumnsCount = row.Count;
            var tempRow = row.Take(itemsToTake).ToList();
            var diff = (columnsNumber * rowObjectColumnsCount) - customRow.Count - tempRow.Count;
            bool rowIsReady;

            if (diff == 0)
            {
                rowIsReady = true;
                itemsToTake = columnsNumber;
            }
            else
            {
                itemsToTake = diff;
                rowIsReady = false;
            }

            customRow.AddRange(tempRow);

            if (!rowIsReady)
            {
                continue;
            }

            var index = hasTableRowNumberColumn ? 1 : 0;

            for (var i = 0; i < customRow.Count; i++)
            {
                if (i > 0 && i % rowObjectColumnsCount == 0)
                {
                    index++; // All columns of an object will create a single cell here.
                }

                customRow[i].PropertyIndex = index;
            }

            if (shouldSkipRow(customRow))
            {
                continue;
            }

            fireRowStartedInjectCustomRowsEvent(customRow);
            addSingleRow(customRow);
            fireRowAddedInjectCustomRowsEvent(customRow);

            customRow.Clear();
        }
    }

    private void printNormalTable()
    {
        if (SharedData.PageSetup.MainTablePreferences.TableType != TableType.NormalTable)
        {
            return;
        }

        var dataSource = SharedData.MainTableDataSource ??
                         throw new InvalidOperationException(message: "MainTableDataSource is null");

        foreach (var row in dataSource.Rows())
        {
            if (row is null)
            {
                continue;
            }

            if (shouldSkipRow(row))
            {
                continue;
            }

            fireRowStartedInjectCustomRowsEvent(row);
            addSingleRow(row);
            fireRowAddedInjectCustomRowsEvent(row);
        }
    }

    private bool shouldSkipRow(IList<CellData> row)
        => SharedData.MainTableEvents?.ShouldSkipRow(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.DataTableRow,
            TableRowData = row,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        }) == true;

    private void addSingleRow(IList<CellData> row)
    {
        SharedData.MainTableEvents?.RowStarted(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.DataTableRow,
            TableRowData = row,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });

        var rowColors = applyRowSettings(row);
        addTableRow(row, rowColors[index: 0], rowColors[index: 1]);

        SharedData.MainTableEvents?.RowAdded(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.DataTableRow,
            TableRowData = row,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });

        _setNumberOfRowsPerPageNeedsNewPage = setNumberOfRowsPerPage();
        _previousTableRowData = row;
        firePageTableAdded(row);
    }

    private void firePageTableAdded(IList<CellData> row)
    {
        if (!_setNumberOfRowsPerPageNeedsNewPage)
        {
            return;
        }

        var args = new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.DataTableRow,
            TableRowData = row,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        };

        SharedData.MainTableEvents?.PageTableAdded(args);
    }

    private void fireRowStartedInjectCustomRowsEvent(IList<CellData> row)
    {
        if (SharedData.MainTableEvents is null)
        {
            return;
        }

        if (SharedData.MainTableEvents.RowStartedInjectCustomRows is null)
        {
            return;
        }

        var args = new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.DataTableRow,
            TableRowData = row,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        };

        var customRows = SharedData.MainTableEvents.RowStartedInjectCustomRows(args);

        if (customRows is null || customRows.Count == 0)
        {
            return;
        }

        foreach (var customRow in customRows)
        {
            if (customRow is null)
            {
                continue;
            }

            addSingleRow(customRow);
        }
    }

    private void fireRowAddedInjectCustomRowsEvent(IList<CellData> row)
    {
        if (SharedData.MainTableEvents is null)
        {
            return;
        }

        if (SharedData.MainTableEvents.RowAddedInjectCustomRows is null)
        {
            return;
        }

        var args = new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.DataTableRow,
            TableRowData = row,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        };

        var customRows = SharedData.MainTableEvents.RowAddedInjectCustomRows(args);

        if (customRows is null || customRows.Count == 0)
        {
            return;
        }

        foreach (var customRow in customRows)
        {
            if (customRow is null)
            {
                continue;
            }

            addSingleRow(customRow);
        }
    }

    private List<BaseColor?> applyRowSettings(IList<CellData> row)
    {
        if (_setNumberOfRowsPerPageNeedsNewPage)
        {
            SharedData.PdfDoc.NewPage();
        }

        var sharedDataTemplate = SharedData.Template ??
                                 throw new InvalidOperationException(message: "SharedData.Template is null");

        var backColor = CurrentRowInfoData.LastOverallDataRowNumber % 2 != 0
            ? sharedDataTemplate.RowBackgroundColor
            : sharedDataTemplate.AlternatingRowBackgroundColor;

        var foreColor = CurrentRowInfoData.LastOverallDataRowNumber % 2 != 0
            ? sharedDataTemplate.RowFontColor
            : sharedDataTemplate.AlternatingRowFontColor;

        CurrentRowInfoData.LastOverallDataRowNumber++;
        CurrentRowInfoData.LastGroupRowNumber++;

        if (GroupsManager.ShouldStartNewGroup(row))
        {
            GroupsManager.StartNewGroup(row, !_setNumberOfRowsPerPageNeedsNewPage);
        }
        else if (CurrentRowInfoData.LastOverallDataRowNumber == 1)
        {
            TableInitAddHeaderAndFooter();
        }

        return [backColor, foreColor];
    }

    private bool setNumberOfRowsPerPage()
    {
        var num = SharedData.PageSetup.MainTablePreferences.NumberOfDataRowsPerPage;

        if (num == 0)
        {
            return false;
        }

        var rowsCount = MainTable.Rows.Count;

        if (rowsCount == 0)
        {
            return false;
        }

        var rowNumber = CurrentRowInfoData.LastOverallDataRowNumber;

        if (rowNumber > 0 && rowNumber % num == 0)
        {
            tryFitToContent();
            SharedData.PdfDoc.Add(MainTable);

            if (MainTable.Rows.Count > 0)
            {
                MainTable.DeleteBodyRows();
            }

            MainTable.SkipFirstHeader = false;

            return true;
        }

        return false;
    }

    /// <summary>
    ///     Finalizing the MainTable's rendering
    /// </summary>
    public void CloseMainTable()
    {
        if (_dataSourceIsEmpty)
        {
            SharedData.MainTableEvents?.MainTableAdded(new EventsArguments
            {
                PdfDoc = SharedData.PdfDoc,
                PdfWriter = SharedData.PdfWriter,
                Table = MainTable,
                ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
                PreviousTableRowData = _previousTableRowData,
                PageSetup = SharedData.PageSetup,
                PdfFont = SharedData.PdfFont,
                PdfColumnsAttributes = SharedData.PdfColumnsAttributes
            });

            return;
        }

        MainTable.ElementComplete = true; //print the last footer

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

            MainGroupTable.AddCell(new PdfPCell(TableHelper.CreateEmptyRowTable(fixedHeight: 30))
            {
                Border = 0
            });

            GroupsManager.AddAllGroupsSummary();

            new TablesInColumns
            {
                PdfDoc = SharedData.PdfDoc,
                PdfWriter = SharedData.PdfWriter,
                PageSetup = SharedData.PageSetup,
                CurrentRowInfoData = CurrentRowInfoData
            }.Wrap(MainGroupTable);
        }
        else
        {
            MainTable.SpacingAfter += MainTable.HeaderHeight + 2.5f;
            tryFitToContent();
            SharedData.PdfDoc.Add(MainTable);

            var lastRow = SharedData.ColumnCellsSummaryData.OrderByDescending(x => x.OverallRowNumber).FirstOrDefault();

            if (lastRow is not null)
            {
                CurrentRowInfoData.LastRenderedRowNumber = lastRow.OverallRowNumber;
            }

            GroupsManager.AddAllGroupsSummary();
        }

        if (MainTable.Rows.Count > 0)
        {
            MainTable.DeleteBodyRows();
        }

        mainTableAdded();
    }

    private void mainTableAdded()
    {
        if (SharedData.MainTableEvents is null)
        {
            return;
        }

        MainTable.SpacingBefore = MainTable.FooterHeight - MainTable.SpacingAfter;
        MainTable.Rows.Clear();
        MainTable.HeaderRows = 0;
        MainTable.FooterRows = 0;

        if (SharedData.IsGroupingEnabled)
        {
            SharedData.MainTableEvents.GroupAdded(new EventsArguments
            {
                PdfDoc = SharedData.PdfDoc,
                PdfWriter = SharedData.PdfWriter,
                Table = MainTable,
                ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
                PreviousTableRowData = CurrentRowInfoData.PreviousTableRowData,
                PageSetup = SharedData.PageSetup,
                PdfFont = SharedData.PdfFont,
                PdfColumnsAttributes = SharedData.PdfColumnsAttributes
            });
        }

        SharedData.MainTableEvents.MainTableAdded(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });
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
    ///     Adds headers and footers rows of the MainTable
    /// </summary>
    public void TableInitAddHeaderAndFooter()
    {
        SharedData.MainTableEvents?.MainTableCreated(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });

        addExtraHeaderRows(name: "for HeaderRows > 0");
        addMainHeaderRow(name: "for HeaderRows > 0");

        addSummaryRemainingRow();
        addPageSummary();
        AddFooterRow(RowType.SummaryRow);

        addExtraHeaderRows(name: "for SkipFirstHeader = true");
        addMainHeaderRow(name: "for SkipFirstHeader = true");
    }

    // Private Methods

    private int getColSpan(int startFrom)
    {
        var initColSpan = 1;

        for (var column = startFrom; column < SharedData.ColumnsCount - 1; column++)
        {
            var headingCell = SharedData.PdfColumnsAttributes[column].HeaderCell ??
                              throw new InvalidOperationException(message: "HeaderCell is null");

            if (headingCell.MergeHeaderCell)
            {
                initColSpan++;
            }
            else
            {
                break;
            }
        }

        return initColSpan;
    }

    private void addMainHeaderRow(string name)
    {
        if (shouldRepeatGroupHeader(name))
        {
            return;
        }

        if (!SharedData.PageSetup.MainTablePreferences.ShowHeaderRow)
        {
            return;
        }

        SharedData.MainTableEvents?.RowStarted(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.HeaderRow,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });

        var column = 0;

        while (column < SharedData.ColumnsCount)
        {
            var initColSpan = 1;

            var headingCell = SharedData.PdfColumnsAttributes[column].HeaderCell ??
                              throw new InvalidOperationException(message: "HeaderCell is null");

            if (headingCell.MergeHeaderCell)
            {
                initColSpan = getColSpan(column);
            }

            TableCellHelper.AddHeaderCell(column, initColSpan);
            column += initColSpan;
        }

        SharedData.MainTableEvents?.RowAdded(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.HeaderRow,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });
    }

    private void addExtraHeaderRows(string name)
    {
        if (SharedData.ExtraHeaderRows == 0)
        {
            return;
        }

        if (shouldRepeatGroupHeader(name))
        {
            return;
        }

        if (!SharedData.PageSetup.MainTablePreferences.ShowHeaderRow)
        {
            return;
        }

        for (var i = 0; i < SharedData.ExtraHeaderRows; i++)
        {
            SharedData.MainTableEvents?.RowStarted(new EventsArguments
            {
                PdfDoc = SharedData.PdfDoc,
                PdfWriter = SharedData.PdfWriter,
                Table = MainTable,
                RowType = RowType.HeaderRow,
                ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
                PreviousTableRowData = _previousTableRowData,
                PageSetup = SharedData.PageSetup,
                PdfFont = SharedData.PdfFont,
                PdfColumnsAttributes = SharedData.PdfColumnsAttributes
            });

            var column = 0;

            while (column < SharedData.ColumnsCount)
            {
                var initColSpan = 1;
                var col = SharedData.PdfColumnsAttributes[column];

                var colHeadingCells = col.HeadingCells ??
                                      throw new InvalidOperationException(message: "HeadingCells is null");

                if (colHeadingCells.Count < i)
                {
                    TableCellHelper.AddExtraHeaderCell(column, initColSpan, new HeadingCell
                    {
                        Caption = ""
                    });
                }
                else
                {
                    if (colHeadingCells[i].MergeHeaderCell)
                    {
                        initColSpan = getExtraRowColSpan(i, column);
                    }

                    TableCellHelper.AddExtraHeaderCell(column, initColSpan, colHeadingCells[i]);
                }

                column += initColSpan;
            }

            SharedData.MainTableEvents?.RowAdded(new EventsArguments
            {
                PdfDoc = SharedData.PdfDoc,
                PdfWriter = SharedData.PdfWriter,
                Table = MainTable,
                RowType = RowType.HeaderRow,
                ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
                PreviousTableRowData = _previousTableRowData,
                PageSetup = SharedData.PageSetup,
                PdfFont = SharedData.PdfFont,
                PdfColumnsAttributes = SharedData.PdfColumnsAttributes
            });
        }
    }

    private int getExtraRowColSpan(int i, int startFrom)
    {
        var initColSpan = 1;

        for (var column = startFrom; column < SharedData.ColumnsCount - 1; column++)
        {
            var headingCells = SharedData.PdfColumnsAttributes[column].HeadingCells ??
                               throw new InvalidOperationException(message: "HeadingCells is null");

            if (headingCells[i].MergeHeaderCell)
            {
                initColSpan++;
            }
            else
            {
                break;
            }
        }

        return initColSpan;
    }

    private bool shouldRepeatGroupHeader(string name)
        => SharedData.IsGroupingEnabled && CurrentRowInfoData.LastGroupNumber > 0 &&
           string.Equals(name, b: "for SkipFirstHeader = true", StringComparison.Ordinal) &&
           SharedData.PageSetup.GroupsPreferences?.RepeatHeaderRowPerGroup == false;

    private void addPageSummary()
    {
        if (SharedData.SummarySettings?.PageSummarySettings is null ||
            !SharedData.SummarySettings.PageSummarySettings.ShowOnEachPage)
        {
            return;
        }

        SharedData.MainTableEvents?.RowStarted(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.PageSummaryRow,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });

        for (var columnNumber = 0; columnNumber < SharedData.ColumnsCount; columnNumber++)
        {
            var sharedDataTemplate = SharedData.Template ??
                                     throw new InvalidOperationException(message: "SharedData.Template is null");

            var backgroundColor = sharedDataTemplate.PageSummaryRowBackgroundColor ??
                                  throw new InvalidOperationException(message: "PageSummaryRowBackgroundColor is null");

            var foreColor = sharedDataTemplate.PageSummaryRowFontColor;
            var col = SharedData.PdfColumnsAttributes[columnNumber];

            var location = -1;

            switch (SharedData.SummarySettings.PageSummarySettings.SummaryLocation)
            {
                case SummaryLocation.AtFirstDefinedAggregateCell:
                    if (columnNumber == getFirstDefinedAggregateCell())
                    {
                        location = columnNumber;
                    }

                    break;
                case SummaryLocation.AtRowNumberColumn:
                    if (columnNumber == 0)
                    {
                        location = 0;
                    }

                    break;
                case SummaryLocation.AtSpecifiedLabelColumnProperty:
                    if (SharedData.SummarySettings.PageSummarySettings.LabelColumnProperty == col.PropertyName)
                    {
                        location = columnNumber;
                    }

                    break;
            }

            if (location != -1)
            {
                TableCellHelper.AddSummaryCell(backgroundColor[index: 0], foreColor, location,
                    CellType.PageSummaryCell, RowType.PageSummaryRow);
            }
            else
            {
                TableCellHelper.AddSummaryCell(backgroundColor[index: 0], foreColor, rawData: null,
                    columnNumber, RowType.PageSummaryRow, CellType.PageSummaryCell);
            }
        }

        SharedData.MainTableEvents?.RowAdded(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.PageSummaryRow,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });
    }

    private void addSummaryRemainingRow()
    {
        if (SharedData.SummarySettings?.PreviousPageSummarySettings is null ||
            !SharedData.SummarySettings.PreviousPageSummarySettings.ShowOnEachPage)
        {
            return;
        }

        SharedData.MainTableEvents?.RowStarted(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.PreviousPageSummaryRow,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });

        for (var columnNumber = 0; columnNumber < SharedData.ColumnsCount; columnNumber++)
        {
            var sharedDataTemplate = SharedData.Template ??
                                     throw new InvalidOperationException(message: "SharedData.Template is null");

            var backgroundColor = sharedDataTemplate.PreviousPageSummaryRowBackgroundColor ??
                                  throw new InvalidOperationException(
                                      message: "PreviousPageSummaryRowBackgroundColor is null");

            var foreColor = sharedDataTemplate.PreviousPageSummaryRowFontColor;
            var col = SharedData.PdfColumnsAttributes[columnNumber];

            var location = -1;

            switch (SharedData.SummarySettings.PreviousPageSummarySettings.SummaryLocation)
            {
                case SummaryLocation.AtFirstDefinedAggregateCell:
                    if (columnNumber == getFirstDefinedAggregateCell())
                    {
                        location = columnNumber;
                    }

                    break;
                case SummaryLocation.AtRowNumberColumn:
                    if (columnNumber == 0)
                    {
                        location = 0;
                    }

                    break;
                case SummaryLocation.AtSpecifiedLabelColumnProperty:
                    if (SharedData.SummarySettings.PreviousPageSummarySettings.LabelColumnProperty == col.PropertyName)
                    {
                        location = columnNumber;
                    }

                    break;
            }

            if (location != -1)
            {
                TableCellHelper.AddPreviousPageSummaryCell(backgroundColor[index: 0], foreColor, location);
            }
            else
            {
                TableCellHelper.AddSummaryCell(backgroundColor[index: 0], foreColor, rawData: null,
                    columnNumber, RowType.PreviousPageSummaryRow, CellType.PreviousPageSummaryCell);
            }
        }

        SharedData.MainTableEvents?.RowAdded(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Table = MainTable,
            RowType = RowType.PreviousPageSummaryRow,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = _previousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes
        });
    }

    private void addTableRow(IList<CellData> rowData, BaseColor? backgroundColor, BaseColor? foreColor)
    {
        var finalRowDataList = new List<CellData>();

        for (var columnNumber = 0; columnNumber < SharedData.ColumnsCount; columnNumber++)
        {
            var col = SharedData.PdfColumnsAttributes[columnNumber];
            CellAttributes cell;

            if (col.IsRowNumber)
            {
                cell = TableCellHelper.AddRowNumberCell(backgroundColor, foreColor, columnNumber);
            }
            else
            {
                GroupsManager.ModifyRowData(rowData);

                cell = TableCellHelper.AddRowCell(rowData, backgroundColor, foreColor,
                    columnNumber);

                updateAggregates(col, cell);
            }

            finalRowDataList.Add(new CellData
            {
                PropertyName = col.PropertyName ?? throw new InvalidOperationException(message: "PropertyName is null"),
                PropertyValue = cell.RowData.Value,
                FormattedValue = cell.RowData.FormattedValue,
                PropertyType = cell.RowData.PropertyType
            });
        }

        if (_exporterManager is null)
        {
            throw new InvalidOperationException(message: "_exporterManager is null");
        }

        _exporterManager.ApplyExporter(finalRowDataList, CurrentRowInfoData);
        CurrentRowInfoData.IsNewGroupStarted = false;
        CurrentRowInfoData.PreviousTableRowData = rowData;
    }

    private void updateAggregates(ColumnAttributes col, CellAttributes cell)
    {
        if (cell is null || col.AggregateFunction is null)
        {
            return;
        }

        col.AggregateFunction.CellAdded(cell.RowData.Value, CurrentRowInfoData.IsNewGroupStarted);

        var columnRowSummary = new SummaryCellData
        {
            CellData = new CellData
            {
                PropertyName = col.PropertyName ?? throw new InvalidOperationException(message: "PropertyName is null"),
                PropertyValue = cell.RowData.Value,
                PropertyType = cell.RowData.PropertyType
            },
            GroupAggregateValue = col.AggregateFunction.GroupValue,
            GroupRowNumber = CurrentRowInfoData.LastGroupRowNumber,
            OverallAggregateValue = col.AggregateFunction.OverallValue,
            OverallRowNumber = CurrentRowInfoData.LastOverallDataRowNumber,
            GroupNumber = CurrentRowInfoData.LastGroupNumber
        };

        SharedData.ColumnCellsSummaryData.Add(columnRowSummary);
    }
}
