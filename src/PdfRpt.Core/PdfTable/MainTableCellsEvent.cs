using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.PdfTable;

/// <summary>
///     This class allows accessing cell's canvas after finishing its rendering to add additional text or graphics.
///     At this point we can add summary cells data.
/// </summary>
public class MainTableCellsEvent : IPdfPCellEvent
{
    private readonly CellAttributes _pdfRptCell;

    /// <summary>
    ///     Allows accessing cell's canvas after finishing its rendering to add additional text or graphics
    /// </summary>
    /// <param name="pdfRptCell">Related cell's attributes</param>
    public MainTableCellsEvent(CellAttributes pdfRptCell) => _pdfRptCell = pdfRptCell;

    /// <summary>
    ///     Represents a main table's cell type.
    /// </summary>
    public CellType CellType { get; set; }

    /// <summary>
    ///     Holds shared info between rendering classes.
    /// </summary>
    public SharedData? SharedData { get; set; }

    /// <summary>
    ///     List of the SummaryCells Data
    /// </summary>
    public IList<SummaryCellData>? SummaryCellsData { get; set; }

    /// <summary>
    ///     Holds last result of the actual rendering engine of iTextSharp during its processes.
    /// </summary>
    public LastRenderedRowData? CurrentRowInfoData { get; set; }

    /// <summary>
    ///     Indicates grouping is enabled or not
    /// </summary>
    public bool IsGroupingEnabled { get; set; }

    /// <summary>
    ///     This method is called at the end of the cell's rendering.
    /// </summary>
    /// <param name="cell">The current cell</param>
    /// <param name="position">The coordinates of the cell</param>
    /// <param name="canvases">An array of PdfContentByte to add text or graphics</param>
    public void CellLayout(PdfPCell cell, Rectangle position, PdfContentByte[] canvases)
    {
        if (cell is null)
        {
            throw new ArgumentNullException(nameof(cell));
        }

        if (position is null)
        {
            throw new ArgumentNullException(nameof(position));
        }

        if (canvases is null)
        {
            throw new ArgumentNullException(nameof(canvases));
        }

        setLastRenderedRowNumber();

        applyCustomCellLayout(cell, position, canvases);
        applyGradientBackground(position, canvases);

        if (_pdfRptCell.SharedData?.PdfColumnAttributes is null)
        {
            return;
        }

        if (_pdfRptCell.SharedData.PdfColumnAttributes.AggregateFunction is null)
        {
            return;
        }

        if (_pdfRptCell.SharedData.PdfColumnAttributes.IsRowNumber)
        {
            return;
        }

        if (_pdfRptCell.RowData.PdfRowType is RowType.PreviousPageSummaryRow or RowType.AllGroupsSummaryRow or
            RowType.PageSummaryRow or RowType.SummaryRow)
        {
            setPagesInfo();
            printSummary(position, canvases);
        }
    }

    private void applyGradientBackground(Rectangle position, PdfContentByte[] canvases)
    {
        if (_pdfRptCell.SharedData is null)
        {
            throw new InvalidOperationException(message: "SharedData is null");
        }

        GradientBackground.ApplyGradientBackground(_pdfRptCell.RowData.PdfRowType, _pdfRptCell.SharedData, position,
            canvases);
    }

    private void applyCustomCellLayout(PdfPCell cell, Rectangle position, PdfContentByte[] canvases)
        => _pdfRptCell.ItemTemplate?.CellRendered(cell, position, canvases,
            _pdfRptCell);

    private object? getRowSummaryData()
        => _pdfRptCell.RowData.PdfRowType == RowType.PageSummaryRow ? thisPageSummary() : getTotalSummaries();

    private object? getTotalSummaries()
    {
        if (_pdfRptCell.SharedData is null)
        {
            throw new InvalidOperationException(message: "SharedData is null");
        }

        var row = CurrentRowInfoData?.LastRenderedRowNumber;
        var propertyName = _pdfRptCell.SharedData.PdfColumnAttributes?.PropertyName;

        var result = SummaryCellsData?.FirstOrDefault(x
            => string.Equals(x.CellData.PropertyName, propertyName, StringComparison.Ordinal) &&
               x.OverallRowNumber == row);

        if (result is null)
        {
            return "";
        }

        return IsGroupingEnabled &&
               _pdfRptCell.RowData.PdfRowType is RowType.SummaryRow or RowType.PreviousPageSummaryRow
            ? result.GroupAggregateValue
            : result.OverallAggregateValue;
    }

    private void printSummary(Rectangle position, PdfContentByte[] canvases)
    {
        if (_pdfRptCell.SharedData is null)
        {
            throw new InvalidOperationException(message: "SharedData is null");
        }

        var rowSummaryDataObj = getRowSummaryData() ?? "";

        var rowSummaryData =
            FuncHelper.ApplyFormula(_pdfRptCell.SharedData.PdfColumnAttributes?.AggregateFunction?.DisplayFormatFormula,
                rowSummaryDataObj);

        _pdfRptCell.BasicProperties.RunDirection ??= PdfRunDirection.LeftToRight;

        if (_pdfRptCell.BasicProperties.RunDirection == PdfRunDirection.RightToLeft)
        {
            rowSummaryData = rowSummaryData.FixWeakCharacters();
        }

        var formattedValue = rowSummaryData.ToSafeString();
        setCellData(rowSummaryDataObj, formattedValue);
        setMainTableEvents();

        var pdfFont = _pdfRptCell.BasicProperties.PdfFont ??
                      throw new InvalidOperationException(message: "pdfFont is null");

        var phrase = pdfFont.FontSelector.Process(_pdfRptCell.RowData.FormattedValue);
        var alignment = getAggregateValuePosition(position);

        ColumnText.ShowTextAligned(canvases[PdfPTable.TEXTCANVAS], (int)alignment.HorizontalAlignment, phrase,
            alignment.X, ((position.Bottom + position.Top) / 2) - 4, rotation: 0,
            (int)_pdfRptCell.BasicProperties.RunDirection, arabicOptions: 0);
    }

    private AggregateValuePosition getAggregateValuePosition(Rectangle position)
    {
        float x;

        _pdfRptCell.BasicProperties.HorizontalAlignment ??= HorizontalAlignment.Center;

        _pdfRptCell.BasicProperties.RunDirection ??= PdfRunDirection.LeftToRight;

        var emptyCell = new PdfPCell();
        var paddingLeft = _pdfRptCell.BasicProperties.PaddingLeft;

        if (paddingLeft.ApproxEquals(f2: 0))
        {
            paddingLeft = emptyCell.PaddingLeft;
        }

        var paddingRight = _pdfRptCell.BasicProperties.PaddingRight;

        if (paddingRight.ApproxEquals(f2: 0))
        {
            paddingRight = emptyCell.PaddingRight;
        }

        var borderWidth = _pdfRptCell.BasicProperties.BorderWidth;

        if (borderWidth.ApproxEquals(f2: 0))
        {
            borderWidth = emptyCell.BorderWidth;
        }

        var alignment = _pdfRptCell.BasicProperties.HorizontalAlignment.Value;

        switch (alignment)
        {
            case HorizontalAlignment.Left:
                if (_pdfRptCell.BasicProperties.RunDirection.Value == PdfRunDirection.RightToLeft)
                {
                    x = position.Right - paddingRight - borderWidth;
                    alignment = HorizontalAlignment.Right;
                }
                else
                {
                    x = position.Left + paddingLeft + borderWidth;
                }

                break;

            case HorizontalAlignment.Right:
                if (_pdfRptCell.BasicProperties.RunDirection.Value == PdfRunDirection.RightToLeft)
                {
                    x = position.Left + paddingLeft + borderWidth;
                    alignment = HorizontalAlignment.Left;
                }
                else
                {
                    x = position.Right - paddingRight - borderWidth;
                }

                break;

            default:
                x = (position.Left + position.Right) / 2;

                break;
        }

        return new AggregateValuePosition
        {
            HorizontalAlignment = alignment,
            X = x
        };
    }

    private void setMainTableEvents()
    {
        if (SharedData?.MainTableEvents is null)
        {
            return;
        }

        if (CurrentRowInfoData is null)
        {
            throw new InvalidOperationException(message: "CurrentRowInfoData is null");
        }

        SharedData.MainTableEvents.CellCreated(new EventsArguments
        {
            PdfDoc = SharedData.PdfDoc,
            PdfWriter = SharedData.PdfWriter,
            Cell = _pdfRptCell,
            CellType = CellType,
            RowType = _pdfRptCell.RowData.PdfRowType,
            ColumnNumber = _pdfRptCell.RowData.ColumnNumber,
            ColumnCellsSummaryData = SharedData.ColumnCellsSummaryData,
            PreviousTableRowData = CurrentRowInfoData.PreviousTableRowData,
            PageSetup = SharedData.PageSetup,
            PdfFont = SharedData.PdfFont,
            PdfColumnsAttributes = SharedData.PdfColumnsAttributes,
            TableRowData = getTableRowData(),
            Table = SharedData.MainTable
        });
    }

    private List<CellData> getTableRowData()
    {
        if (SharedData?.ColumnCellsFinalSummaryData is null)
        {
            throw new InvalidOperationException(message: "SharedData is null");
        }

        if (CurrentRowInfoData is null)
        {
            throw new InvalidOperationException(message: "CurrentRowInfoData is null");
        }

        return
        [
            .. SharedData.ColumnCellsFinalSummaryData.Where(x
                    => x.LastRenderedRowNumber == CurrentRowInfoData.LastRenderedRowNumber &&
                       x.PdfRowType == _pdfRptCell.RowData.PdfRowType)
                .Select(x => new CellData
                {
                    PropertyValue = x.Value,
                    FormattedValue = x.FormattedValue,
                    PropertyName = x.PropertyName ??
                                   throw new InvalidOperationException(message: "PropertyName is null"),
                    PropertyIndex = x.ColumnNumber,
                    PropertyType = x.PropertyType
                })
        ];
    }

    private void setCellData(object rowSummaryData, string formattedValue)
    {
        if (_pdfRptCell.SharedData is null || SharedData is null)
        {
            throw new InvalidOperationException(message: "SharedData is null");
        }

        if (CurrentRowInfoData is null)
        {
            throw new InvalidOperationException(message: "CurrentRowInfoData is null");
        }

        _pdfRptCell.RowData ??= new CellRowData();

        _pdfRptCell.RowData.FormattedValue = formattedValue;
        _pdfRptCell.RowData.Value = rowSummaryData;
        _pdfRptCell.RowData.PropertyName = _pdfRptCell.SharedData.PdfColumnAttributes?.PropertyName;
        _pdfRptCell.RowData.LastRenderedRowNumber = CurrentRowInfoData.LastRenderedRowNumber;

        SharedData.ColumnCellsFinalSummaryData.Add(_pdfRptCell.RowData);
    }

    private void setLastRenderedRowNumber()
    {
        if (_pdfRptCell.SharedData is null)
        {
            throw new InvalidOperationException(message: "SharedData is null");
        }

        if (CurrentRowInfoData is null)
        {
            throw new InvalidOperationException(message: "CurrentRowInfoData is null");
        }

        if (_pdfRptCell.SharedData.DataRowNumber <= 0)
        {
            return;
        }

        if (_pdfRptCell.SharedData.DataRowNumber <= CurrentRowInfoData.LastRenderedRowNumber)
        {
            return;
        }

        CurrentRowInfoData.LastRenderedRowNumber = _pdfRptCell.SharedData.DataRowNumber;
        CurrentRowInfoData.LastRenderedGroupNumber = _pdfRptCell.SharedData.GroupNumber;
    }

    private void setPagesInfo()
    {
        if (CurrentRowInfoData is null)
        {
            throw new InvalidOperationException(message: "CurrentRowInfoData is null");
        }

        CurrentRowInfoData.PagesBoundaries ??= new List<int>();

        if (!CurrentRowInfoData.PagesBoundaries.Contains(CurrentRowInfoData.LastRenderedRowNumber))
        {
            CurrentRowInfoData.PagesBoundaries.Add(CurrentRowInfoData.LastRenderedRowNumber);
        }
    }

    private object thisPageSummary()
    {
        if (CurrentRowInfoData is null)
        {
            throw new InvalidOperationException(message: "CurrentRowInfoData is null");
        }

        var pageBoundary = CurrentRowInfoData.PagesBoundaries.OrderByDescending(x => x).Take(count: 2).ToList();

        if (pageBoundary.Count == 0)
        {
            return "";
        }

        int firstRowOfThePage, lastRowOfThePage;

        if (pageBoundary.Count == 1)
        {
            firstRowOfThePage = 1;
            lastRowOfThePage = pageBoundary[index: 0];
        }
        else
        {
            firstRowOfThePage = pageBoundary[index: 1] + 1;
            lastRowOfThePage = pageBoundary[index: 0];
        }

        if (_pdfRptCell.SharedData is null)
        {
            throw new InvalidOperationException(message: "SharedData is null");
        }

        var propertyName = _pdfRptCell.SharedData.PdfColumnAttributes?.PropertyName;

        var list = SummaryCellsData?.Where(x
                => x.CellData.PropertyName == propertyName && x.OverallRowNumber >= firstRowOfThePage &&
                   x.OverallRowNumber <= lastRowOfThePage)
            .ToList();

        return _pdfRptCell.SharedData.PdfColumnAttributes?.AggregateFunction?.ProcessingBoundary(list) ?? "";
    }
}
