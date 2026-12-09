using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.ColumnItemsTemplates;

public class MyCustomCellTemplate : IColumnItemsTemplate
{
    private readonly Random _rnd = new();

    public void CellRendered(PdfPCell cell, Rectangle position, PdfContentByte[] canvases,
        CellAttributes attributes)
    {
    }

    public CellBasicProperties? BasicProperties { get; set; }

    public Func<IList<CellData>?, CellBasicProperties?>? ConditionalFormatFormula { get; set; }

    public PdfPCell RenderingCell(CellAttributes attributes)
    {
        var pdfCell = new PdfPCell();

        var table = new PdfGrid(numColumns: 1)
        {
            RunDirection = PdfWriter.RUN_DIRECTION_LTR
        };

        var filePath = Path.Combine(TestUtils.GetBaseDir(), path2: "Images",
            string.Create(CultureInfo.InvariantCulture, $"{_rnd.Next(minValue: 1, maxValue: 5):00}.png"));

        var photo = filePath.GetITextSharpImageFromImageFile();

        table.AddCell(new PdfPCell(photo, fit: true)
        {
            Border = 0,
            VerticalAlignment = Element.ALIGN_BOTTOM,
            HorizontalAlignment = Element.ALIGN_CENTER
        });

        var name = attributes?.RowData?.TableRowData.GetSafeStringValueOf(property: "User");

        table.AddCell(new PdfPCell(attributes?.BasicProperties?.PdfFont?.FontSelector.Process(name))
        {
            Border = 0,
            HorizontalAlignment = Element.ALIGN_CENTER
        });

        pdfCell.AddElement(table);

        return pdfCell;
    }
}
