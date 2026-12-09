using PdfRpt.Core.Contracts;
using PdfRpt.Core.FooterTemplates;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Defines dynamic footer of the pages by using iTextSharp's limited HTML to PDF capabilities (HTMLWorker class).
/// </summary>
public class HtmlFooterProviderBuilder
{
    internal HtmlFooterProvider HtmlFooterProvider { get; } = new();

    /// <summary>
    ///     Properties of page footers.
    /// </summary>
    public void PageFooterProperties(FooterBasicProperties properties)
        => HtmlFooterProvider.FooterProperties = properties;

    /// <summary>
    ///     Returns dynamic HTML content of the page footer.
    /// </summary>
    public void AddPageFooter(Func<FooterData, string> footer) => HtmlFooterProvider.AddPageFooter = footer;
}
