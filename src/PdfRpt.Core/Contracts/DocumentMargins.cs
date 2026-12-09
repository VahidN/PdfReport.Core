namespace PdfRpt.Core.Contracts;

/// <summary>
///     New document's margins
/// </summary>
public class DocumentMargins
{
    /// <summary>
    ///     The margin on the left
    /// </summary>
    public float Left { get; set; }

    /// <summary>
    ///     The margin on the right
    /// </summary>
    public float Right { get; set; }

    /// <summary>
    ///     The margin on the top
    /// </summary>
    public float Top { get; set; }

    /// <summary>
    ///     The margin on the bottom
    /// </summary>
    public float Bottom { get; set; }
}
