using iTextSharp.text.pdf;
using PdfRpt.Core.ColumnsItemsTemplates;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Defines how to display the current cell's data
/// </summary>
public class InlineFieldBuilder
{
    internal InlineField InlineField { get; } = new();

    /// <summary>
    ///     Table's Cells Definitions. If you don't set this value,
    ///     it will be filled by using current template's settings internally.
    /// </summary>
    public void BasicProperties(CellBasicProperties properties) => InlineField.BasicProperties = properties;

    /// <summary>
    ///     Defines the current cell's properties, based on the other cells values.
    ///     Here IList contains actual row's cells values.
    ///     It can be null.
    /// </summary>
    public void ConditionalFormatFormula(Func<IList<CellData>?, CellBasicProperties?>? formula)
        => InlineField.ConditionalFormatFormula = formula;

    /// <summary>
    ///     It will be called at the end of the cell's rendering.
    /// </summary>
    public void DrawOnCell(Action<InlineFieldData> cell) => InlineField.DrawOnCell = cell;

    /// <summary>
    ///     Custom cell's content template as a PdfPCell
    /// </summary>
    public void RenderCell(Func<InlineFieldData, PdfPCell> cell) => InlineField.RenderCell = cell;
}
