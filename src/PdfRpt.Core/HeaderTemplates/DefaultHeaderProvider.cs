using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.ColumnsItemsTemplates;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.HeaderTemplates;

/// <summary>
///     Defines dynamic headers for pages and individual groups.
/// </summary>
public class DefaultHeaderProvider : IPageHeader
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public DefaultHeaderProvider()
    {
        GroupHeaderColumnsNumber = 1;
        MessageFontColor = new BaseColor(Color.Black.ToArgb());
        MessageFontStyle = DocumentFontStyle.Bold;
    }

    /// <summary>
    ///     A message to show.
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    ///     Message's FontColor.
    /// </summary>
    public BaseColor MessageFontColor { get; set; }

    /// <summary>
    ///     Message's FontStyle.
    /// </summary>
    public DocumentFontStyle MessageFontStyle { get; set; }

    /// <summary>
    ///     Message's font.
    /// </summary>
    public IPdfFont? PdfFont { get; set; }

    /// <summary>
    ///     An optional logo path.
    /// </summary>
    public string? ImagePath { get; set; }

    /// <summary>
    ///     A Possible run direction value, left-to-right or right-to-left.
    ///     If you don't specify the RunDirection, the PdfRunDirection.RightToLeft will be used.
    /// </summary>
    public PdfRunDirection? RunDirection { get; set; }

    /// <summary>
    ///     Return dynamic cells of the group header.
    /// </summary>
    public Func<IList<CellData>?, IList<SummaryCellData>?, List<CellAttributes?>?>? GroupHeaderCells { get; set; }

    /// <summary>
    ///     Number of columns of GroupHeader.
    /// </summary>
    public int GroupHeaderColumnsNumber { get; set; }

    /// <summary>
    ///     Fires when a new groups is being created.
    /// </summary>
    /// <param name="pdfDoc"></param>
    /// <param name="pdfWriter"></param>
    /// <param name="newGroupInfo"></param>
    /// <param name="summaryData"></param>
    /// <returns></returns>
    public PdfGrid? RenderingGroupHeader(Document pdfDoc, PdfWriter pdfWriter, IList<CellData>? newGroupInfo,
        IList<SummaryCellData>? summaryData)
    {
        if (GroupHeaderCells is null)
        {
            return null;
        }

        var cells = GroupHeaderCells(newGroupInfo, summaryData) ?? [];

        foreach (var cell in cells)
        {
            cell?.BasicProperties?.PdfFont ??= PdfFont;
        }

        return TableHelper.SimpleTable(GroupHeaderColumnsNumber, cells, BaseColor.White);
    }

    /// <summary>
    ///     Fires when a new page is being added.
    /// </summary>
    /// <param name="pdfDoc"></param>
    /// <param name="pdfWriter"></param>
    /// <param name="summaryData"></param>
    /// <returns></returns>
    public PdfGrid RenderingReportHeader(Document pdfDoc, PdfWriter pdfWriter, IList<SummaryCellData>? summaryData)
        => TableHelper.SimpleTable(columnsNumber: 1, new List<CellAttributes?>
        {
            new()
            {
                BasicProperties = new CellBasicProperties
                {
                    HorizontalAlignment = HorizontalAlignment.Center,
                    ShowBorder = false,
                    FontColor = new BaseColor(Color.Black.ToArgb()),
                    BackgroundColor = null
                },
                RowData = new CellRowData
                {
                    Value = ImagePath,
                    PdfRowType = RowType.MainHeaderRow
                },
                ItemTemplate = new ImageFilePathField()
            },
            new()
            {
                BasicProperties = new CellBasicProperties
                {
                    BorderColor = BaseColor.Black,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    PdfFont = PdfFont,
                    RunDirection = RunDirection ?? PdfRunDirection.RightToLeft,
                    FontColor = MessageFontColor,
                    ShowBorder = false,
                    BackgroundColor = null,
                    PdfFontStyle = MessageFontStyle
                },
                RowData = new CellRowData
                {
                    Value = Message,
                    PdfRowType = RowType.MainHeaderRow
                }
            },
            null
        }, showBorder: true);
}
