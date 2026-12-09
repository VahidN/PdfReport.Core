using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;
using PdfRpt.Core.Helper.HtmlToPdf;

namespace PdfRpt.Core.HeaderTemplates;

/// <summary>
///     Defines dynamic headers for pages and individual groups by using iTextSharp's limited HTML to PDF capabilities
///     (HTMLWorker class).
/// </summary>
public class HtmlHeaderProvider : IPageHeader
{
    /// <summary>
    ///     Properties of page headers.
    /// </summary>
    public HeaderBasicProperties? PageHeaderProperties { get; set; }

    /// <summary>
    ///     Properties of group headers.
    /// </summary>
    public HeaderBasicProperties? GroupHeaderProperties { get; set; }

    /// <summary>
    ///     Returns dynamic HTML content of the group header.
    /// </summary>
    public Func<HeaderData, string>? AddGroupHeader { get; set; }

    /// <summary>
    ///     Returns dynamic HTML content of the page header.
    /// </summary>
    public Func<HeaderData, string>? AddPageHeader { get; set; }

    /// <summary>
    ///     Fires when a new groups is being created.
    /// </summary>
    public PdfGrid RenderingGroupHeader(Document pdfDoc, PdfWriter pdfWriter, IList<CellData>? newGroupInfo,
        IList<SummaryCellData>? summaryData)
    {
        if (AddGroupHeader is null)
        {
            throw new InvalidOperationException(message: "AddGroupHeader is null");
        }

        if (GroupHeaderProperties is null)
        {
            throw new InvalidOperationException(message: "GroupHeaderProperties is null");
        }

        var groupHeaderHtml = AddGroupHeader(new HeaderData
        {
            NewGroupInfo = newGroupInfo,
            PdfDoc = pdfDoc,
            PdfWriter = pdfWriter,
            SummaryData = summaryData
        });

        return createTable(groupHeaderHtml, GroupHeaderProperties);
    }

    /// <summary>
    ///     Fires when a new page is being added.
    /// </summary>
    public PdfGrid RenderingReportHeader(Document pdfDoc, PdfWriter pdfWriter, IList<SummaryCellData>? summaryData)
    {
        if (AddPageHeader is null)
        {
            throw new InvalidOperationException(message: "AddPageHeader is null");
        }

        if (PageHeaderProperties is null)
        {
            throw new InvalidOperationException(message: "PageHeaderProperties is null");
        }

        var pageHeaderHtml = AddPageHeader(new HeaderData
        {
            NewGroupInfo = null,
            PdfDoc = pdfDoc,
            PdfWriter = pdfWriter,
            SummaryData = summaryData
        });

        return createTable(pageHeaderHtml, PageHeaderProperties);
    }

    private static PdfGrid createTable(string html, HeaderBasicProperties basicProperties)
    {
        var table = new PdfGrid(numColumns: 1)
        {
            RunDirection = (int)basicProperties.RunDirection,
            WidthPercentage = basicProperties.TableWidthPercentage
        };

        var htmlCell = new HtmlWorkerHelper
        {
            PdfFont = basicProperties.PdfFont ?? throw new InvalidOperationException(message: "PdfFont is null"),
            HorizontalAlignment = basicProperties.HorizontalAlignment,
            Html = html,
            RunDirection = basicProperties.RunDirection,
            StyleSheet = basicProperties.StyleSheet
        }.RenderHtml();

        htmlCell.HorizontalAlignment = (int)basicProperties.HorizontalAlignment;
        htmlCell.Border = 0;
        table.AddCell(htmlCell);

        if (basicProperties.ShowBorder)
        {
            return table.AddBorderToTable(basicProperties.BorderColor, basicProperties.SpacingBeforeTable);
        }

        table.SpacingBefore = basicProperties.SpacingBeforeTable;

        return table;
    }
}
