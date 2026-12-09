namespace PdfRpt.Core.Helper;

/// <summary>
///     Equivalent names of a group
/// </summary>
public class NumberWord
{
    /// <summary>
    ///     Digit's group
    /// </summary>
    public DigitGroup Group { get; set; }

    /// <summary>
    ///     Number to word language
    /// </summary>
    public Language Language { get; set; }

    /// <summary>
    ///     Equivalent names
    /// </summary>
    public IList<string> Names { get; set; } = [];
}
