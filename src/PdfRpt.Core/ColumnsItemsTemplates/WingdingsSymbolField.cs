using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.ColumnsItemsTemplates;

/// <summary>
///     Displaying the current cell's data as a Wingdings symbol.
/// </summary>
public class WingdingsSymbolField : IColumnItemsTemplate
{
    /// <summary>
    ///     Displaying the current cell's data as a Wingdings symbol.
    /// </summary>
    public WingdingsSymbolField()
    {
        if (!FontFactory.IsRegistered(WingdingsFontPath))
        {
            FontFactory.Register(WingdingsFontPath);
        }
    }

    /// <summary>
    ///     Wingdings FontPath
    /// </summary>
    public string WingdingsFontPath => Path.Combine(FontsDirPath.SystemFontsFolder, path2: "WINGDING.TTF");

    /// <summary>
    ///     Choose a  Wingdings symbol based on the passed value.
    /// </summary>
    public Func<IList<CellData>?, Wingdings?>? OnSelectSymbol { get; set; }

    /// <summary>
    ///     Defines the current cell's properties, based on the other cells values.
    ///     Here IList contains actual row's cells values.
    ///     It can be null.
    /// </summary>
    public Func<IList<CellData>?, CellBasicProperties?>? ConditionalFormatFormula { get; set; }

    /// <summary>
    ///     Table's Cells Definitions. If you don't set this value, it will be filled by using current template's settings
    ///     internally.
    /// </summary>
    public CellBasicProperties? BasicProperties { get; set; }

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

        if (OnSelectSymbol is null)
        {
            throw new InvalidOperationException(message: "Please set the OnSelectSymbol formula.");
        }

        var font = FontFactory.GetFont(WingdingsFontPath, BaseFont.IDENTITY_H, embedded: true,
            attributes.BasicProperties?.PdfFont?.Size ?? -1f, Font.NORMAL, attributes.BasicProperties?.FontColor);

        var symbol = OnSelectSymbol.Invoke(attributes.RowData?.TableRowData) ??
                     throw new InvalidOperationException(message: "RowData?.TableRowData is not set.");

        return new PdfPCell(new Phrase(new Chunk((char)symbol, font)));
    }
}
