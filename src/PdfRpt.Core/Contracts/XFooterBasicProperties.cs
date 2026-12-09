namespace PdfRpt.Core.Contracts;

/// <summary>
///     Properties of pages footers
/// </summary>
public class XFooterBasicProperties : XHeaderBasicProperties
{
    /// <summary>
    ///     Properties of pages footers
    /// </summary>
    public XFooterBasicProperties()
    {
        SpacingBeforeTable = 7f;
        TotalPagesCountTemplateHeight = 10;
        TotalPagesCountTemplateWidth = 50;
    }

    /// <summary>
    ///     Height of the template.
    /// </summary>
    public float TotalPagesCountTemplateHeight { get; set; }

    /// <summary>
    ///     Width of the template.
    /// </summary>
    public float TotalPagesCountTemplateWidth { get; set; }
}
