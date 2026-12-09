using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.Calendar;

/// <summary>
///     Draw's CellLayout
/// </summary>
public class GradientCellEvent : IPdfPCellEvent
{
    /// <summary>
    ///     Gradient's Start Color. Set it to null to make it disappear.
    /// </summary>
    public BaseColor? GradientStartColor { get; set; }

    /// <summary>
    ///     Gradient's End Color. Set it to null to make it disappear.
    /// </summary>
    public BaseColor? GradientEndColor { get; set; }

    /// <summary>
    ///     Draw CellLayout
    /// </summary>
    public void CellLayout(PdfPCell cell, Rectangle position, PdfContentByte[] canvases)
        => position.DrawGradientBackground(canvases, GradientStartColor, GradientEndColor);
}
