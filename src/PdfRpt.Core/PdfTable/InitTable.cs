using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.PdfTable;

/// <summary>
///     Initializes the MainTable's settings
/// </summary>
public class InitTable
{
    private int _footerRows;
    private int _headerRows;

    /// <summary>
    ///     Holds shared info between rendering classes.
    /// </summary>
    public required SharedData SharedData { get; set; }

    /// <summary>
    ///     Holds last result of the actual rendering engine of iTextSharp during its processes.
    /// </summary>
    public required LastRenderedRowData CurrentRowInfoData { get; set; }

    /// <summary>
    ///     MainTable of the PdfRpt
    /// </summary>
    public PdfGrid? MainTable { get; private set; }

    /// <summary>
    ///     Helps rendering main table's cells
    /// </summary>
    public TableCellHelper? TableCellHelper { get; private set; }

    private bool showAllGroupsSummaryRow
    {
        get
        {
            if (SharedData.PageSetup.GroupsPreferences is null)
            {
                return false;
            }

            return SharedData.PageSetup.GroupsPreferences.ShowAllGroupsSummaryRow;
        }
    }

    // Public Methods (2)

    /// <summary>
    ///     Creates and initializes the MainTable's settings
    /// </summary>
    public void CreateMainTable()
    {
        setHeaderAndFooterRows();

        var len = SharedData.ColumnsWidths.Length;

        if (SharedData.IsMainTableHorizontalStackPanel)
        {
            len = SharedData.HorizontalStackPanelColumnsPerRow;
        }

        if (len == 0)
        {
            throw new InvalidOperationException(message: "At least one column should be defined or visible.");
        }

        if (SharedData.PageSetup.PagePreferences.RunDirection is null)
        {
            SharedData.PageSetup.PagePreferences.RunDirection = PdfRunDirection.LeftToRight;
        }

        setDefaultSpacingAfterForGroups();

        MainTable = new PdfGrid(len)
        {
            RunDirection = (int)SharedData.PageSetup.PagePreferences.RunDirection,
            WidthPercentage = SharedData.PageSetup.MainTablePreferences.WidthPercentage,
            HeadersInEvent = true,
            HeaderRows = _headerRows,
            FooterRows = _footerRows,
            SkipFirstHeader = true,
            SplitLate = SharedData.PageSetup.MainTablePreferences.SplitLate,
            SpacingAfter = SharedData.PageSetup.MainTablePreferences.SpacingAfter,
            SpacingBefore = SharedData.PageSetup.MainTablePreferences.SpacingBefore,
            KeepTogether = SharedData.PageSetup.MainTablePreferences.KeepTogether,
            SplitRows = SharedData.PageSetup.MainTablePreferences.SplitRows
        };

        setWidths();

        TableCellHelper = new TableCellHelper
        {
            SharedData = SharedData,
            MainTable = MainTable,
            CurrentRowInfoData = CurrentRowInfoData,
            ShowAllGroupsSummaryRow = showAllGroupsSummaryRow
        };
    }

    private void setDefaultSpacingAfterForGroups()
    {
        if (SharedData.PageSetup.MainTablePreferences.SpacingAfter > 0)
        {
            return;
        }

        if (SharedData.IsGroupingEnabled)
        {
            SharedData.PageSetup.MainTablePreferences.SpacingAfter = 20;
        }
    }

    private void setWidths() //todo: remove duplicates
    {
        if (MainTable is null)
        {
            throw new InvalidOperationException(message: "MainTable is null.");
        }

        switch (SharedData.PageSetup.MainTablePreferences.ColumnsWidthsType)
        {
            case TableColumnWidthType.Relative:
                if (SharedData.PageSetup.MainTablePreferences.TableType == TableType.NormalTable)
                {
                    MainTable.SetWidths(SharedData.ColumnsWidths);
                }

                break;
            case TableColumnWidthType.Absolute:
                if (SharedData.PageSetup.MainTablePreferences.TableType == TableType.NormalTable)
                {
                    MainTable.SetTotalWidth(SharedData.ColumnsWidths);
                }

                break;
            case TableColumnWidthType.FitToContent:
            case TableColumnWidthType.EquallySized:
                break;
        }
    }

    // Private Methods (9)

    private void applyPageSummary()
    {
        if (areSettingsNull())
        {
            return;
        }

        if (SharedData.SummarySettings?.PageSummarySettings.ShowOnEachPage == false)
        {
            return;
        }

        if (SharedData.SummarySettings?.PageSummarySettings.ShowOnEachPage == true)
        {
            _headerRows++;
            _footerRows++;
        }
    }

    private void applyShowMainTableHeaderRow()
    {
        if (!SharedData.PageSetup.MainTablePreferences.ShowHeaderRow)
        {
            _headerRows--;
        }
    }

    private bool areSettingsNull()
        => SharedData.SummarySettings?.OverallSummarySettings is null ||
           SharedData.SummarySettings.PreviousPageSummarySettings is null;

    private void checkNullValue()
    {
        if (SharedData.SummarySettings is null)
        {
            _headerRows = 1;
            _footerRows = 0;

            return;
        }

        if (SharedData.SummarySettings.PreviousPageSummarySettings is null)
        {
            SharedData.SummarySettings.PreviousPageSummarySettings = new SummaryCellAttributes
            {
                ShowOnEachPage = false
            };
        }

        if (SharedData.SummarySettings.OverallSummarySettings is null)
        {
            SharedData.SummarySettings.OverallSummarySettings = new SummaryCellAttributes
            {
                ShowOnEachPage = false
            };
        }

        if (SharedData.SummarySettings.PageSummarySettings is null)
        {
            SharedData.SummarySettings.PageSummarySettings = new SummaryCellAttributes
            {
                ShowOnEachPage = false
            };
        }
    }

    private void dontShowSummaryDontShowRemaining()
    {
        if (areSettingsNull())
        {
            return;
        }

        if (SharedData.SummarySettings?.OverallSummarySettings.ShowOnEachPage == false &&
            !SharedData.SummarySettings.PreviousPageSummarySettings.ShowOnEachPage)
        {
            _headerRows = 1;
            _footerRows = 0;
        }
    }

    private void dontShowSummaryShowRemaining()
    {
        if (areSettingsNull())
        {
            return;
        }

        if (SharedData.SummarySettings?.OverallSummarySettings.ShowOnEachPage == false &&
            SharedData.SummarySettings.PreviousPageSummarySettings.ShowOnEachPage)
        {
            _headerRows = 2;
            _footerRows = 0;
        }
    }

    private void setHeaderAndFooterRows()
    {
        _headerRows = 3;
        _footerRows = 1;

        checkNullValue();
        showSummaryShowRemaining();
        dontShowSummaryShowRemaining();
        showSummaryDontShowRemaining();
        dontShowSummaryDontShowRemaining();
        applyPageSummary();
        applyShowMainTableHeaderRow();
        setAdditionalHeadingCellsRows();
        setRepeatGroupHeaderRow();
    }

    private void setRepeatGroupHeaderRow()
    {
        if (!SharedData.IsGroupingEnabled)
        {
            return;
        }

        if (SharedData.PageSetup.GroupsPreferences?.RepeatGroupHeaderRowPerPage != true)
        {
            return;
        }

        _headerRows++;
    }

    private void setAdditionalHeadingCellsRows()
    {
        var numberOfAdditionalHeaderRows = 0;

        foreach (var item in SharedData.PdfColumnsAttributes.Where(x
                     => x.HeadingCells is not null && (x.IsVisible || x.IncludeInGrouping)))
        {
            if (numberOfAdditionalHeaderRows < item.HeadingCells?.Count)
            {
                numberOfAdditionalHeaderRows = item.HeadingCells.Count;
            }
        }

        SharedData.ExtraHeaderRows = numberOfAdditionalHeaderRows;
        _headerRows += numberOfAdditionalHeaderRows;
    }

    private void showSummaryDontShowRemaining()
    {
        if (areSettingsNull())
        {
            return;
        }

        if (SharedData.SummarySettings?.OverallSummarySettings.ShowOnEachPage == true &&
            !SharedData.SummarySettings.PreviousPageSummarySettings.ShowOnEachPage)
        {
            _headerRows = 2;
            _footerRows = 1;
        }
    }

    private void showSummaryShowRemaining()
    {
        if (areSettingsNull())
        {
            return;
        }

        if (SharedData.SummarySettings?.OverallSummarySettings.ShowOnEachPage == true &&
            SharedData.SummarySettings.PreviousPageSummarySettings.ShowOnEachPage)
        {
            _headerRows = 3; //take first 3 rows
            _footerRows = 1; //last one is footer and the rest are headers
        }
    }
}
