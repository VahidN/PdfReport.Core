using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FunctionalTests.Models;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.ColumnItemsTemplates;

public class MailingLabelCellTemplate : IColumnItemsTemplate
{
    private readonly Random _rnd = new();

    /// <summary>
    ///     This method is called at the end of the cell's rendering.
    /// </summary>
    /// <param name="cell">The current cell</param>
    /// <param name="position">The coordinates of the cell</param>
    /// <param name="canvases"></param>
    /// <param name="attributes">Current cell's custom attributes</param>
    public void CellRendered(PdfPCell cell, Rectangle position, PdfContentByte[] canvases,
        CellAttributes attributes)
    {
    }

    /// <summary>
    /// </summary>
    public CellBasicProperties? BasicProperties { get; set; }

    /// <summary>
    ///     Defines the current cell's properties, based on the other cells values.
    ///     Here IList contains actual row's cells values.
    ///     It can be null.
    /// </summary>
    public Func<IList<CellData>?, CellBasicProperties?>? ConditionalFormatFormula { get; set; }

    /// <summary>
    /// </summary>
    /// <returns></returns>
    public PdfPCell RenderingCell(CellAttributes attributes)
    {
        if (attributes is null)
        {
            throw new ArgumentNullException(nameof(attributes));
        }

        var pdfCell = new PdfPCell();

        var table = new PdfGrid(numColumns: 1)
        {
            RunDirection = PdfWriter.RUN_DIRECTION_LTR
        };

        var fileName = string.Create(CultureInfo.InvariantCulture, $"{_rnd.Next(minValue: 1, maxValue: 5):00}.png");
        var photo = TestUtils.GetImagePath(fileName).GetITextSharpImageFromImageFile();

        table.AddCell(new PdfPCell(photo)
        {
            Border = 0,
            MinimumHeight = photo.Height,
            VerticalAlignment = Element.ALIGN_BOTTOM
        });

        var name = attributes.RowData.TableRowData.GetSafeStringValueOf<User>(x => x.Name);

        table.AddCell(new PdfPCell(attributes.BasicProperties.PdfFont?.FontSelector.Process(name))
        {
            Border = 0
        });

        var lastName = attributes.RowData.TableRowData.GetSafeStringValueOf<User>(x => x.LastName);

        table.AddCell(new PdfPCell(attributes.BasicProperties.PdfFont?.FontSelector.Process(lastName))
        {
            Border = 0
        });

        pdfCell.AddElement(table);

        return pdfCell;
    }
}
