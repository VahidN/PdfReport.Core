using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;
using Rectangle = iTextSharp.text.Rectangle;

namespace PdfRpt.Core.ColumnsItemsTemplates;

/// <summary>
///     Displaying current cell's data as text plus a ProgressBar
/// </summary>
public class ProgressBarField : IColumnItemsTemplate
{
    /// <summary>
    ///     Progress bar's background color, if ProgressBarColorFormula is not specified.
    /// </summary>
    public Color ProgressBarColor { get; set; }

    /// <summary>
    ///     Progress bar's background color based on the current row's values.
    /// </summary>
    public Func<IList<CellData>?, Color?>? ProgressBarColorFormula { get; set; }

    /// <summary>
    ///     Indicates whether the percentage text should be displayed or not
    /// </summary>
    public bool ShowPercentText { get; set; }

    /// <summary>
    ///     Table's Cells Definitions. If you don't set this value, it will be filled by using current template's settings
    ///     internally.
    /// </summary>
    public CellBasicProperties? BasicProperties { get; set; }

    /// <summary>
    ///     Defines the current cell's properties, based on the other cells values.
    ///     Here IList contains actual row's cells values.
    ///     It can be null.
    /// </summary>
    public Func<IList<CellData>?, CellBasicProperties?>? ConditionalFormatFormula { get; set; }

    /// <summary>
    ///     This method is called at the end of the cell's rendering.
    /// </summary>
    /// <param name="cell">The current cell</param>
    /// <param name="position">The coordinates of the cell</param>
    /// <param name="canvases">An array of PdfContentByte to add text or graphics</param>
    /// <param name="attributes">Current cell's custom attributes</param>
    public void CellRendered(PdfPCell cell, Rectangle position, PdfContentByte[] canvases,
        CellAttributes attributes)
    {
        if (position is null)
        {
            throw new ArgumentNullException(nameof(position));
        }

        if (canvases is null)
        {
            throw new ArgumentNullException(nameof(canvases));
        }

        if (attributes is null)
        {
            throw new ArgumentNullException(nameof(attributes));
        }

        var contentByte = canvases[PdfPTable.BACKGROUNDCANVAS];
        contentByte.SaveState();

        if (ProgressBarColorFormula is not null)
        {
            ProgressBarColor = ProgressBarColorFormula(attributes.RowData?.TableRowData ??
                                                       throw new InvalidOperationException(
                                                           message: "RowData.TableRowData is not set.")) ?? Color.Azure;
        }

        contentByte.SetColorFill(new BaseColor(ProgressBarColor.ToArgb()));

        contentByte.Rectangle(position.Left, position.Bottom, position.Width * getPercent(attributes) / 100,
            position.Height);

        contentByte.Fill();
        contentByte.RestoreState();
    }

    /// <summary>
    ///     Custom cell's content template as a PdfPCell
    /// </summary>
    /// <returns>Content as a PdfPCell</returns>
    public PdfPCell RenderingCell(CellAttributes attributes)
    {
        if (attributes is null)
        {
            throw new ArgumentNullException(nameof(attributes));
        }

        if (ShowPercentText)
        {
            var data = FuncHelper.ApplyFormula(attributes.BasicProperties?.DisplayFormatFormula,
                attributes.RowData?.Value);

            attributes.RowData?.FormattedValue = data;

            if (attributes.BasicProperties?.RunDirection is PdfRunDirection.RightToLeft)
            {
                data = data.FixWeakCharacters();
            }

            var phrase = attributes.BasicProperties?.PdfFont?.FontSelector.Process(data.ToSafeString());

            return new PdfPCell(phrase);
        }

        var emptyPhrase = attributes.BasicProperties?.PdfFont?.FontSelector.Process(text: "");

        return new PdfPCell(emptyPhrase);
    }

    private static float getPercent(CellAttributes attributes)
        => attributes.RowData?.Value is null
            ? 0
            : float.Parse(attributes.RowData.Value.ToSafeString(), CultureInfo.InvariantCulture);
}
