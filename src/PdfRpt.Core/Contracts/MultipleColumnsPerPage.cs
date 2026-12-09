namespace PdfRpt.Core.Contracts;

/// <summary>
///     Wrapping main table in multiple columns per pages
/// </summary>
public class MultipleColumnsPerPage
{
    /// <summary>
    ///     Width of the each column
    /// </summary>
    public float ColumnsWidth { get; set; }

    /// <summary>
    ///     Gap/Margin between columns
    /// </summary>
    public float ColumnsGap { get; set; }

    /// <summary>
    ///     Number of the columns per pages
    /// </summary>
    public int ColumnsPerPage { get; set; }

    /// <summary>
    ///     Sets starting from right of the screen
    /// </summary>
    public bool IsRightToLeft { get; set; }

    /// <summary>
    ///     A gap between the main table and the header
    /// </summary>
    public float TopMargin { get; set; }
}
