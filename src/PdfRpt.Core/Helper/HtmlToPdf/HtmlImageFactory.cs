using System.util;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;

namespace PdfRpt.Core.Helper.HtmlToPdf;

/// <summary>
///     Custom HTML Image provider.
/// </summary>
/// <remarks>
///     ctor.
/// </remarks>
public class HtmlImageFactory(
    Image image) : IImageProvider
{
    /// <summary>
    ///     Returns a PDF image
    /// </summary>
    public Image GetImage(string src, INullValueDictionary<string, string> h, ChainedProperties cprops,
        IDocListener doc)
    {
        if (src is null)
        {
            throw new ArgumentNullException(nameof(src));
        }

        return src.Equals(value: "TotalPagesNumber", StringComparison.OrdinalIgnoreCase)
            ? image
            : Image.GetInstance(src);
    }
}
