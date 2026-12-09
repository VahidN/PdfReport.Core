using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.ColumnsItemsTemplates;

/// <summary>
///     Displaying current cell's data as a Barcode
/// </summary>
public class BarcodeField : IColumnItemsTemplate
{
    private readonly Barcode _barcode;

    /// <summary>
    ///     Displaying current cell's data as a Barcode.
    /// </summary>
    /// <param name="barcode">An instance of iTextSharp.text.pdf.BarcodeXYZ</param>
    public BarcodeField(Barcode barcode) => _barcode = barcode;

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
    ///     Custom cell's content template as a PdfPCell.
    /// </summary>
    /// <returns>Content as a PdfPCell</returns>
    public PdfPCell RenderingCell(CellAttributes attributes)
    {
        if (attributes is null)
        {
            throw new ArgumentNullException(nameof(attributes));
        }

        var data =
            FuncHelper.ApplyFormula(attributes.BasicProperties?.DisplayFormatFormula, attributes.RowData?.Value) ??
            throw new InvalidOperationException(message: "barcode is not set.");

        attributes.RowData?.FormattedValue = data;

        var img = _barcode.GetBarcodeImage(data,
            attributes.SharedData?.PdfWriter.DirectContent ??
            throw new InvalidOperationException(message: "SharedData.PdfWriter is not set."));

        return new PdfPCell(img)
        {
            PaddingTop = 5
        };
    }
}
