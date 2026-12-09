using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.HeaderTemplates;

/// <summary>
///     Defines dynamic headers for pages and individual groups.
/// </summary>
public class InlineHeaderProvider : IPageHeader
{
    /// <summary>
    ///     Returns dynamic content of the group header.
    /// </summary>
    public Func<HeaderData, PdfGrid>? AddGroupHeader { get; set; }

    /// <summary>
    ///     Returns dynamic content of the page header.
    /// </summary>
    public Func<HeaderData, PdfGrid>? AddPageHeader { get; set; }

    /// <summary>
    ///     Fires when a new groups is being created.
    /// </summary>
    public PdfGrid? RenderingGroupHeader(Document pdfDoc, PdfWriter pdfWriter, IList<CellData>? newGroupInfo,
        IList<SummaryCellData>? summaryData)
    {
        if (AddGroupHeader is null)
        {
            return null;
        }

        return AddGroupHeader(new HeaderData
        {
            NewGroupInfo = newGroupInfo,
            PdfDoc = pdfDoc,
            PdfWriter = pdfWriter,
            SummaryData = summaryData
        });
    }

    /// <summary>
    ///     Fires when a new page is being added.
    /// </summary>
    public PdfGrid? RenderingReportHeader(Document pdfDoc, PdfWriter pdfWriter, IList<SummaryCellData>? summaryData)
        => AddPageHeader?.Invoke(new HeaderData
        {
            NewGroupInfo = null,
            PdfDoc = pdfDoc,
            PdfWriter = pdfWriter,
            SummaryData = summaryData
        });
}
