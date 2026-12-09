using PdfRpt.Core.Contracts;
using PdfRpt.Core.HeaderTemplates;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Defines dynamic headers for pages and individual groups.
/// </summary>
public class InlineHeaderProviderBuilder
{
    internal InlineHeaderProvider InlineHeaderProvider { get; } = new();

    /// <summary>
    ///     Returns dynamic content of the group header.
    /// </summary>
    public void AddGroupHeader(Func<HeaderData, PdfGrid> header) => InlineHeaderProvider.AddGroupHeader = header;

    /// <summary>
    ///     Returns dynamic content of the page header.
    /// </summary>
    public void AddPageHeader(Func<HeaderData, PdfGrid> header) => InlineHeaderProvider.AddPageHeader = header;
}
