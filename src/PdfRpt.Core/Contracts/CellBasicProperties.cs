using iTextSharp.text;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     Basic properties of the main table's cells
/// </summary>
public class CellBasicProperties
{
    /// <summary>
    ///     Height of each row will be calculated automatically based on its content.
    ///     Also, you can set the FixedHeight to define the height yourself.
    ///     In this case the overflowed text with be trimmed.
    ///     Set FixedHeight to zero (its default value) to ignore this setting.
    /// </summary>
    public float FixedHeight { get; set; }

    /// <summary>
    ///     Height of each row will be calculated automatically based on its content.
    ///     To assure a certain cell height, without losing any content, you can set the MinimumHeight.
    ///     Set MinimumHeight to zero (its default value) to ignore this setting.
    /// </summary>
    public float MinimumHeight { get; set; }

    /// <summary>
    ///     Cell's padding value
    /// </summary>
    public float CellPadding { get; set; }

    /// <summary>
    ///     Cell's PaddingBottom value
    /// </summary>
    public float PaddingBottom { get; set; }

    /// <summary>
    ///     Cell's PaddingLeft value
    /// </summary>
    public float PaddingLeft { get; set; }

    /// <summary>
    ///     Cell's PaddingRight value
    /// </summary>
    public float PaddingRight { get; set; }

    /// <summary>
    ///     Cell's PaddingTop value
    /// </summary>
    public float PaddingTop { get; set; }

    /// <summary>
    ///     Cell's border width value
    /// </summary>
    public float BorderWidth { get; set; }

    /// <summary>
    ///     Cell's font value
    /// </summary>
    public IPdfFont? PdfFont { get; set; }

    /// <summary>
    ///     Cell's font's style value
    /// </summary>
    public DocumentFontStyle? PdfFontStyle { get; set; }

    /// <summary>
    ///     Cell's content rotation angle value
    /// </summary>
    public int Rotation { get; set; }

    /// <summary>
    ///     Cell's run direction value, LTR or RTL
    /// </summary>
    public PdfRunDirection? RunDirection { get; set; }

    /// <summary>
    ///     Sets visibility of the cell's border
    /// </summary>
    public bool ShowBorder { get; set; }

    /// <summary>
    ///     Cell's background color value
    /// </summary>
    public BaseColor? BackgroundColor { get; set; }

    /// <summary>
    ///     Cell's border color value
    /// </summary>
    public BaseColor? BorderColor { get; set; }

    /// <summary>
    ///     Cell's font color value
    /// </summary>
    public BaseColor? FontColor { get; set; }

    /// <summary>
    ///     Cell's template horizontal alignment  value
    /// </summary>
    public HorizontalAlignment? HorizontalAlignment { get; set; }

    /// <summary>
    ///     Fires before each cell of this column is being rendered as a string.
    ///     Now you have time to manipulate the received object and apply your custom formatting function.
    ///     It can be null.
    /// </summary>
    public Func<object?, string?>? DisplayFormatFormula { get; set; }
}
