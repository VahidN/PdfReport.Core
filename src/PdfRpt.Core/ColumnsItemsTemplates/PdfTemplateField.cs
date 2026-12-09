using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.ColumnsItemsTemplates;

/// <summary>
///     Using an AcroForm or a simple pdf template file as the Cells template.
/// </summary>
public class PdfTemplateField : IColumnItemsTemplate
{
    private Image? _image;

    /// <summary>
    ///     An AcroForm or a simple pdf template file's path.
    ///     Only first page of the passed AcroForm makes sense here as a cell's template!
    /// </summary>
    public required string PdfTemplatePath { get; set; }

    /// <summary>
    ///     Gives you the Row's data and AcroForm to set form.SetField method.
    ///     It can be null.
    /// </summary>
    public Action<IList<CellData>, AcroFields, PdfStamper>? OnFillAcroForm { get; set; }

    private bool shouldUseCachedImage => OnFillAcroForm is null && _image is not null;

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

        if (shouldUseCachedImage)
        {
            return new PdfPCell(_image, fit: true);
        }

        createImageFromImportedPage(attributes);

        return _image is null
            ? throw new InvalidOperationException(message: "_image is null.")
            : new PdfPCell(_image, fit: true);
    }

    private void createImageFromImportedPage(CellAttributes attributes)
    {
        if (OnFillAcroForm is not null)
        {
            _image = attributes.SharedData?.PdfWriter.GetITextSharpImageFromAcroForm(PdfTemplatePath,
                attributes.RowData?.TableRowData ??
                throw new InvalidOperationException(message: "RowData.TableRowData is not set."), OnFillAcroForm,
                attributes.BasicProperties?.PdfFont?.Fonts ??
                throw new InvalidOperationException(message: "PdfFont.Fonts is not set."));
        }
        else
        {
            _image = attributes.SharedData?.PdfWriter.GetITextSharpImageFromPdfTemplate(PdfTemplatePath);
        }
    }
}
