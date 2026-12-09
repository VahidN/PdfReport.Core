using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.PdfTable;

/// <summary>
///     Renders MainTable's Rows
/// </summary>
public class RenderMainTable
{
    private IDataSource? _bodyDataSource;
    private int _columnsCount;
    private SharedData? _commonManagersInfoData;
    private AdHocColumnsConventions? _conventions;
    private IList<string?>? _groupByProperties;
    private InitTable? _initTable;
    private bool _isGroupingEnabled;
    private IList<ColumnAttributes>? _originalPdfColumnsDefinitions;
    private DocumentPreferences? _pageSetup;
    private List<ColumnAttributes>? _pdfColumnsDefinitions;
    private IPdfFont? _pdfRptFont;
    private IPageHeader? _pdfRptHeader;
    private SummaryCellSettings? _pdfRptSummarySettings;
    private RowsManager? _rowsManager;
    private Events? _rptEvents;
    private ITableTemplate? _rptTemplate;
    private bool _shouldWrapTablesInColumns;
    private TableCellHelper? _tableCellHelper;

    public PdfGrid? MainTable { get; private set; }

    public PdfGrid? MainGroupTable { get; private set; }

    /// <summary>
    ///     List of the summaries data
    /// </summary>
    public IList<SummaryCellData>? ColumnSummaryCellsData { get; set; }

    /// <summary>
    ///     Holds last result of the actual rendering engine of iTextSharp during its processes
    /// </summary>
    public LastRenderedRowData? CurrentRowInfoData { get; set; }

    /// <summary>
    ///     Pdf Document object
    /// </summary>
    public Document? PdfDoc { get; set; }

    /// <summary>
    ///     Main interface of PdfRpt
    /// </summary>
    public required IPdfReportData PdfRptData { get; set; }

    /// <summary>
    ///     PdfWriter object
    /// </summary>
    public PdfWriter? PdfWriter { get; set; }

    // Public Methods (1)

    /// <summary>
    ///     Starts rendering of the MainTable
    /// </summary>
    public void AddToDocument()
    {
        initData();

        if (_rowsManager is null)
        {
            throw new InvalidOperationException(message: "_rowsManager is null");
        }

        _rowsManager.AddMainTableRows();
        _rowsManager.CloseMainTable();
    }

    // Private Methods (9)

    private void initData()
    {
        setLocalCache();
        setColumnsVisibility();
        setColumnsDefinitions();
        setSharedData();
        initTable();
        initWrapping();
        initManagers();
    }

    private void initManagers()
    {
        _rowsManager = new RowsManager
        {
            SharedData =
                _commonManagersInfoData ??
                throw new InvalidOperationException(message: "_commonManagersInfoData is null"),
            TableCellHelper =
                _tableCellHelper ?? throw new InvalidOperationException(message: "_tableCellHelper is null"),
            MainTable = MainTable ?? throw new InvalidOperationException(message: "_mainTable is null"),
            MainGroupTable = MainGroupTable,
            CurrentRowInfoData = CurrentRowInfoData ??
                                 throw new InvalidOperationException(message: "CurrentRowInfoData is null"),
            GroupsManager = null!
        };

        var groupsManager = new GroupsManager
        {
            SharedData = _commonManagersInfoData,
            InitTable = _initTable ?? throw new InvalidOperationException(message: "_initTable is null"),
            MainTable = MainTable,
            CurrentRowInfoData = CurrentRowInfoData,
            TableCellHelper = _tableCellHelper,
            MainGroupTable = MainGroupTable,
            RowsManager = _rowsManager
        };

        _rowsManager.GroupsManager = groupsManager;
    }

    private void initTable()
    {
        _initTable = new InitTable
        {
            SharedData =
                _commonManagersInfoData ??
                throw new InvalidOperationException(message: "_commonManagersInfoData is null"),
            CurrentRowInfoData = CurrentRowInfoData ??
                                 throw new InvalidOperationException(message: "CurrentRowInfoData is null")
        };

        _initTable.CreateMainTable();
        MainTable = _initTable.MainTable;
        _tableCellHelper = _initTable.TableCellHelper;
    }

    private void initWrapping()
    {
        if (!_shouldWrapTablesInColumns)
        {
            return;
        }

        if (_pageSetup is null)
        {
            throw new InvalidOperationException(message: "_pageSetup is null");
        }

        _pageSetup.PagePreferences.RunDirection ??= PdfRunDirection.LeftToRight;

        MainGroupTable = new PdfGrid(numColumns: 1)
        {
            SplitLate = false,
            WidthPercentage = 100,
            RunDirection = (int)_pageSetup.PagePreferences.RunDirection
        };
    }

    private void setSharedData()
        => _commonManagersInfoData = new SharedData
        {
            PageSetup = _pageSetup ?? throw new InvalidOperationException(message: "_pageSetup is null"),
            MainTableEvents = _rptEvents,
            GroupByProperties =
                _groupByProperties ?? throw new InvalidOperationException(message: "_groupByProperties is null"),
            IsGroupingEnabled = _isGroupingEnabled,
            Header = _pdfRptHeader,
            ShouldWrapTablesInColumns = _shouldWrapTablesInColumns,
            PdfColumnsAttributes =
                _pdfColumnsDefinitions ??
                throw new InvalidOperationException(message: "_pdfColumnsDefinitions is null"),
            SummarySettings = _pdfRptSummarySettings,
            ColumnCellsSummaryData =
                ColumnSummaryCellsData ??
                throw new InvalidOperationException(message: "ColumnSummaryCellsData is null"),
            Template = _rptTemplate,
            PdfFont = _pdfRptFont ?? throw new InvalidOperationException(message: "_pdfRptFont is null"),
            PdfDoc = PdfDoc ?? throw new InvalidOperationException(message: "PdfDoc is null"),
            PdfWriter = PdfWriter ?? throw new InvalidOperationException(message: "PdfWriter is null"),
            MainTableDataSource = _bodyDataSource,
            ColumnsCount = _columnsCount,
            OriginalPdfColumnsAttributes = _originalPdfColumnsDefinitions,
            MainTable = MainTable,
            MainGroupTable = MainGroupTable
        };

    private void setColumnsDefinitions()
    {
        if (_pdfColumnsDefinitions is null)
        {
            throw new InvalidOperationException(message: "_pdfColumnsDefinitions is null");
        }

        _columnsCount = _pdfColumnsDefinitions.Count;
        ColumnSummaryCellsData = new List<SummaryCellData>();

        if (_pageSetup is null)
        {
            throw new InvalidOperationException(message: "_pageSetup is null");
        }

        _shouldWrapTablesInColumns = _pageSetup.MultipleColumnsPerPage?.ColumnsPerPage > 1;
    }

    private void setColumnsVisibility()
    {
        _pageSetup = PdfRptData.DocumentPreferences;
        _originalPdfColumnsDefinitions = PdfRptData.PdfColumnsAttributes;
        var areColumnsAdHoc = false;

        if (_bodyDataSource is null)
        {
            throw new InvalidOperationException(message: "_bodyDataSource is null");
        }

        if (_originalPdfColumnsDefinitions is null || _originalPdfColumnsDefinitions.Count == 0)
        {
            areColumnsAdHoc = true;

            if (_conventions is null)
            {
                throw new InvalidOperationException(message: "_conventions is null");
            }

            _originalPdfColumnsDefinitions =
                new AdHocPdfColumnDefinitions(_bodyDataSource, _conventions).CreatePdfColumnDefinitions();
        }

        var visibleColumns = _conventions?.VisibleColumnNames;
        _bodyDataSource.ApplyPropertyDataAnnotations(_originalPdfColumnsDefinitions, visibleColumns, areColumnsAdHoc);

        if (_pageSetup.GroupsPreferences is null ||
            _pageSetup.GroupsPreferences.GroupType is GroupType.HideGroupingColumns)
        {
            _pdfColumnsDefinitions =
            [
                .. _originalPdfColumnsDefinitions.Where(x => x is { IsVisible: true, IncludeInGrouping: false })
                    .OrderBy(x => x.Order)
            ];
        }

        if (_pageSetup.GroupsPreferences?.GroupType is GroupType.IncludeGroupingColumns)
        {
            _pdfColumnsDefinitions =
            [
                .. _originalPdfColumnsDefinitions.Where(x => x.IsVisible || x.IncludeInGrouping)
                    .OrderBy(x => x.Order)
            ];
        }

        if (_pageSetup.MainTablePreferences.TableType == TableType.HorizontalStackPanel)
        {
            if (_pageSetup is null)
            {
                throw new InvalidOperationException(message: "_pageSetup is null");
            }

            if (_pdfColumnsDefinitions is null)
            {
                throw new InvalidOperationException(message: "_pdfColumnsDefinitions is null");
            }

            var horizontalStackPanelPreferences = _pageSetup.MainTablePreferences.HorizontalStackPanelPreferences ??
                                                  throw new InvalidOperationException(
                                                      message: "horizontalStackPanelPreferences is null");

            var columnsCount = horizontalStackPanelPreferences.ColumnsPerRow;
            var tempColumnsDefinitions = _pdfColumnsDefinitions.Where(x => !x.IsRowNumber).ToList();

            while (_pdfColumnsDefinitions.Count < columnsCount)
            {
                _pdfColumnsDefinitions.AddRange(tempColumnsDefinitions);
            }

            _pdfColumnsDefinitions = [.. _pdfColumnsDefinitions.Take(columnsCount)];
        }

        if (_originalPdfColumnsDefinitions is null)
        {
            throw new InvalidOperationException(message: "_originalPdfColumnsDefinitions is null");
        }

        _groupByProperties =
        [
            .. _originalPdfColumnsDefinitions.Where(x => x.IncludeInGrouping).Select(x => x.PropertyName)
        ];

        _isGroupingEnabled = _originalPdfColumnsDefinitions.Any(x => x.IncludeInGrouping);
    }

    private void setLocalCache()
    {
        if (PdfRptData.MainTableDataSource is null)
        {
            throw new InvalidOperationException(message: "MainTableDataSource is null or empty.");
        }

        _bodyDataSource = PdfRptData.MainTableDataSource();
        _rptTemplate = PdfRptData.Template ?? new BasicTemplateProvider(BasicTemplate.NullTemplate);
        _pdfRptSummarySettings = PdfRptData.SummarySettings;
        _rptEvents = PdfRptData.MainTableEvents;
        _pdfRptFont = PdfRptData.PdfFont;
        _pdfRptHeader = PdfRptData.Header;
        _conventions = PdfRptData.AdHocColumnsConventions;
    }
}
