namespace PdfRpt.Core.Contracts;

/// <summary>
///     A watermark text to display
/// </summary>
public class DiagonalWatermark
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public DiagonalWatermark()
    {
        FillOpacity = 0.5f;
        StrokeOpacity = 1;
    }

    /// <summary>
    ///     Watermark text to display
    /// </summary>
    public required string Text { get; set; }

    /// <summary>
    ///     Possible run direction values, left-to-right or right-to-left
    /// </summary>
    public PdfRunDirection? RunDirection { get; set; }

    /// <summary>
    ///     Custom font's definitions
    /// </summary>
    public required IPdfFont Font { get; set; }

    /// <summary>
    ///     Transparency setting. Default FillOpacity is 0.5f.
    /// </summary>
    public float FillOpacity { get; set; }

    /// <summary>
    ///     Transparency setting. Default StrokeOpacity is 1f.
    /// </summary>
    public float StrokeOpacity { get; set; }
}
