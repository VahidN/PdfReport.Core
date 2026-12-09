using PdfRpt.Core.Contracts;
using PdfRpt.Core.HeaderTemplates;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Defines dynamic headers for pages and individual groups by using iTextSharp's limited HTML to PDF capabilities
///     (HTMLWorker class).
/// </summary>
public class HtmlHeaderProviderBuilder
{
    internal HtmlHeaderProvider HtmlHeaderProvider { get; } = new();

    /// <summary>
    ///     Properties of pages headerds.
    /// </summary>
    public void PageHeaderProperties(HeaderBasicProperties data) => HtmlHeaderProvider.PageHeaderProperties = data;

    /// <summary>
    ///     Properties of groups headerds.
    /// </summary>
    public void GroupHeaderProperties(HeaderBasicProperties data) => HtmlHeaderProvider.GroupHeaderProperties = data;

    /// <summary>
    ///     Returns dynamic HTML content of the group header.
    /// </summary>
    public void AddGroupHeader(Func<HeaderData, string> header) => HtmlHeaderProvider.AddGroupHeader = header;

    /// <summary>
    ///     Returns dynamic HTML content of the page header.
    /// </summary>
    public void AddPageHeader(Func<HeaderData, string> header) => HtmlHeaderProvider.AddPageHeader = header;
}
