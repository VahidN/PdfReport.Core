namespace PdfRpt.Core.Contracts;

/// <summary>
///     Properties of pages footers
/// </summary>
public class FooterBasicProperties : HeaderBasicProperties
{
    /// <summary>
    ///     Properties of pages footers
    /// </summary>
    public FooterBasicProperties()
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
