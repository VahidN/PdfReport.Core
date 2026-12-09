using iTextSharp.text;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.HeaderTemplates;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Default Header Provider Builder Class.
/// </summary>
public class DefaultHeaderProviderBuilder
{
    /// <summary>
    ///     ctor.
    /// </summary>
    /// <param name="pdfReport"></param>
    public DefaultHeaderProviderBuilder(PdfReport pdfReport)
    {
        if (pdfReport is null)
        {
            throw new ArgumentNullException(nameof(pdfReport));
        }

        DefaultHeaderProvider = new DefaultHeaderProvider
        {
            PdfFont = pdfReport.DataBuilder.PdfFont
        };
    }

    /// <summary>
    ///     Gets the Default Header Provider.
    /// </summary>
    internal DefaultHeaderProvider DefaultHeaderProvider { get; }

    /// <summary>
    ///     A message to show.
    /// </summary>
    public void Message(string value) => DefaultHeaderProvider.Message = value;

    /// <summary>
    ///     Message's FontColor.
    /// </summary>
    public void MessageFontColor(BaseColor color) => DefaultHeaderProvider.MessageFontColor = color;

    /// <summary>
    ///     Message's FontStyle.
    /// </summary>
    public void MessageFontStyle(DocumentFontStyle fontStyle) => DefaultHeaderProvider.MessageFontStyle = fontStyle;

    /// <summary>
    ///     An optional logo path.
    /// </summary>
    public void ImagePath(string path) => DefaultHeaderProvider.ImagePath = path;

    /// <summary>
    ///     A Possible run direction value, left-to-right or right-to-left.
    ///     If you don't specify the RunDirection, the PdfRunDirection.RightToLeft will be used.
    /// </summary>
    public void RunDirection(PdfRunDirection? direction) => DefaultHeaderProvider.RunDirection = direction;

    /// <summary>
    ///     Return dynamic cells of the group header.
    /// </summary>
    public void GroupHeaderCells(Action<HeaderCellsBuilder> headerCellsBuilder)
        => DefaultHeaderProvider.GroupHeaderCells = (rowdata, summaryData) =>
        {
            var builder = new HeaderCellsBuilder
            {
                RowData = rowdata,
                SummaryData = summaryData
            };

            headerCellsBuilder(builder);

            return builder.HeaderCells;
        };

    /// <summary>
    ///     Number of columns of GroupHeader.
    /// </summary>
    public void GroupHeaderColumnsNumber(int columnsNumber)
        => DefaultHeaderProvider.GroupHeaderColumnsNumber = columnsNumber;
}
