using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Helper;

/// <summary>
///     Draws a rectangular gradient background color.
/// </summary>
public static class GradientBackground
{
    /// <summary>
    ///     Draws a rectangular gradient background color.
    /// </summary>
    /// <param name="pdfRowType">Main table's row types</param>
    /// <param name="sharedData">PdfCells Shared Data</param>
    /// <param name="position">The coordinates of the cell</param>
    /// <param name="canvases">An array of PdfContentByte to add text or graphics</param>
    public static void ApplyGradientBackground(RowType pdfRowType, CellSharedData sharedData, Rectangle position,
        PdfContentByte[] canvases)
    {
        if (sharedData is null)
        {
            throw new ArgumentNullException(nameof(sharedData));
        }

        BaseColor? startColor = null;
        BaseColor? endColor = null;

        switch (pdfRowType)
        {
            case RowType.HeaderRow:
                var colors = sharedData.Template.HeaderBackgroundColor;

                if (colors is null || colors.Count < 2)
                {
                    return;
                }

                startColor = colors[index: 0];
                endColor = colors[index: 1];

                break;
            case RowType.PreviousPageSummaryRow:
                var baseColors = sharedData.Template.PreviousPageSummaryRowBackgroundColor;

                if (baseColors is null || baseColors.Count < 2)
                {
                    return;
                }

                startColor = baseColors[index: 0];
                endColor = baseColors[index: 1];

                break;
            case RowType.SummaryRow:
            case RowType.AllGroupsSummaryRow:
                var backgroundColors = sharedData.Template.SummaryRowBackgroundColor;

                if (backgroundColors is null || backgroundColors.Count < 2)
                {
                    return;
                }

                startColor = backgroundColors[index: 0];
                endColor = backgroundColors[index: 1];

                break;
            case RowType.PageSummaryRow:
                var rowBackgroundColors = sharedData.Template.PageSummaryRowBackgroundColor;

                if (rowBackgroundColors is null || rowBackgroundColors.Count < 2)
                {
                    return;
                }

                startColor = rowBackgroundColors[index: 0];
                endColor = rowBackgroundColors[index: 1];

                break;
        }

        position.DrawGradientBackground(canvases, startColor, endColor);
    }

    /// <summary>
    ///     Draws a rectangular gradient background color.
    /// </summary>
    /// <param name="position">The coordinates of the cell</param>
    /// <param name="canvases">An array of PdfContentByte to add text or graphics</param>
    /// <param name="startColor">Gradient's Start Color</param>
    /// <param name="endColor">Gradient's End Color</param>
    public static void DrawGradientBackground(this Rectangle position, PdfContentByte[] canvases, BaseColor? startColor,
        BaseColor? endColor)
    {
        if (position is null)
        {
            throw new ArgumentNullException(nameof(position));
        }

        if (canvases is null)
        {
            throw new ArgumentNullException(nameof(canvases));
        }

        if (startColor is null || endColor is null)
        {
            return;
        }

        var cb = canvases[PdfPTable.BACKGROUNDCANVAS];
        cb.SaveState();

        var shading = PdfShading.SimpleAxial(cb.PdfWriter, position.Left, position.Top,
            position.Left, position.Bottom, startColor,
            endColor);

        var shadingPattern = new PdfShadingPattern(shading);

        cb.SetShadingFill(shadingPattern);

        cb.Rectangle(position.Left, position.Bottom, position.Width,
            position.Height);

        cb.Fill();

        cb.RestoreState();
    }
}
