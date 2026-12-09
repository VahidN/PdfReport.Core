using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;
using PdfRpt.Core.Helper.HtmlToPdf;

namespace PdfRpt.Core.ColumnsItemsTemplates;

/// <summary>
///     Using iTextSharp's limited HTML to PDF capabilities.
/// </summary>
public class HtmlField : IColumnItemsTemplate
{
    /// <summary>
    ///     Defines styles for HTMLWorker.
    /// </summary>
    public StyleSheet? StyleSheet { get; set; }

    /// <summary>
    ///     Table's Cells Definitions. If you don't set this value, it will be filled by using current template's settings
    ///     internally.
    /// </summary>
    public CellBasicProperties? BasicProperties { get; set; }

    /// <summary>
    ///     Defines the current cell's properties, based on the other cells values.
    ///     Here IList contains actual row's cells values.
    ///     It can be null.
    /// </summary>
    public Func<IList<CellData>?, CellBasicProperties?>? ConditionalFormatFormula { get; set; }

    /// <summary>
    ///     This method is called at the end of the cell's rendering.
    /// </summary>
    /// <param name="cell">The current cell</param>
    /// <param name="position">The coordinates of the cell</param>
    /// <param name="canvases">An array of PdfContentByte to add text or graphics</param>
    /// <param name="attributes">Current cell's custom attributes</param>
    public void CellRendered(PdfPCell cell, Rectangle position, PdfContentByte[] canvases,
        CellAttributes attributes)
    {
    }

    /// <summary>
    ///     Custom cell's content template as a PdfPCell
    /// </summary>
    /// <returns>Content as a PdfPCell</returns>
    public PdfPCell RenderingCell(CellAttributes attributes)
    {
        if (attributes is null)
        {
            throw new ArgumentNullException(nameof(attributes));
        }

        var html =
            FuncHelper.ApplyFormula(attributes.BasicProperties?.DisplayFormatFormula, attributes.RowData?.Value) ?? "";

        attributes.RowData?.FormattedValue = html;

        return new HtmlWorkerHelper
        {
            PdfFont =
                attributes.BasicProperties?.PdfFont ??
                throw new InvalidOperationException(message: "BasicProperties.PdfFont is not set."),
            HorizontalAlignment = attributes.BasicProperties?.HorizontalAlignment ?? HorizontalAlignment.Left,
            Html = html,
            RunDirection = attributes.BasicProperties?.RunDirection ?? PdfRunDirection.LeftToRight,
            StyleSheet = StyleSheet
        }.RenderHtml();
    }
}
