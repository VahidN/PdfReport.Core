using PdfRpt.Core.Contracts;
using PdfRpt.Core.FooterTemplates;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Defines dynamic footer of the pages.
/// </summary>
public class InlineFooterProviderBuilder
{
    internal InlineFooterProvider InlineFooterProvider { get; } = new();

    /// <summary>
    ///     Properties of page footers.
    /// </summary>
    public void FooterProperties(FooterBasicProperties properties)
        => InlineFooterProvider.FooterProperties = properties;

    /// <summary>
    ///     Returns dynamic content of the page footer.
    /// </summary>
    public void AddPageFooter(Func<FooterData, PdfGrid> footer) => InlineFooterProvider.AddPageFooter = footer;
}
