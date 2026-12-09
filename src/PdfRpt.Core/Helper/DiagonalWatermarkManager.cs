using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Helper;

/// <summary>
///     A class to encapsulate the diagonal watermark related methods.
/// </summary>
public class DiagonalWatermarkManager
{
    private PdfTemplate? _watermarkTemplate;

    /// <summary>
    ///     Document settings
    /// </summary>
    public required DocumentPreferences PageSetup { get; set; }

    /// <summary>
    ///     Apply Watermark to the added templates
    /// </summary>
    /// <param name="document">PDF Document</param>
    public void ApplyWatermark(Document document)
    {
        if (document is null)
        {
            throw new ArgumentNullException(nameof(document));
        }

        var diagonalWatermark = PageSetup.DiagonalWatermark;

        if (diagonalWatermark is null)
        {
            return;
        }

        var textAngle = (float)getHypotenuseAngleInDegreesFrom(document.PageSize.Height, document.PageSize.Width);
        var text = diagonalWatermark.Text;

        diagonalWatermark.RunDirection ??= PdfRunDirection.LeftToRight;

        if (diagonalWatermark.RunDirection == PdfRunDirection.RightToLeft)
        {
            text = text.FixWeakCharacters();
        }

        var phrase = diagonalWatermark.Font.FontSelector.Process(text.ToSafeString());

        ColumnText.ShowTextAligned(_watermarkTemplate, Element.ALIGN_CENTER, phrase,
            document.PageSize.Width / 2, document.PageSize.Height / 2, textAngle,
            (int)diagonalWatermark.RunDirection, arabicOptions: 0);
    }

    /// <summary>
    ///     Create an empty template
    /// </summary>
    /// <param name="writer">PdfWriter</param>
    /// <param name="document">PDF Document</param>
    public void InitWatermarkTemplate(PdfWriter writer, Document document)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        if (document is null)
        {
            throw new ArgumentNullException(nameof(document));
        }

        if (PageSetup.DiagonalWatermark is null)
        {
            return;
        }

        _watermarkTemplate = writer.DirectContent.CreateTemplate(document.PageSize.Width, document.PageSize.Height);
    }

    /// <summary>
    ///     Add an empty template to each page
    /// </summary>
    /// <param name="writer">PdfWriter</param>
    public void ReserveWatermarkSpace(PdfWriter writer)
    {
        if (writer is null)
        {
            throw new ArgumentNullException(nameof(writer));
        }

        if (_watermarkTemplate is null)
        {
            return;
        }

        var canvas = writer.DirectContent;
        canvas.SaveState();

        canvas.SetGState(new PdfGState
        {
            FillOpacity = PageSetup.DiagonalWatermark?.FillOpacity ?? 0,
            StrokeOpacity = PageSetup.DiagonalWatermark?.StrokeOpacity ?? 0
        });

        canvas.AddTemplate(_watermarkTemplate, x: 0, y: 0);
        canvas.RestoreState();
    }

    private static double getHypotenuseAngleInDegreesFrom(double opposite, double adjacent)
    {
        var radians = Math.Atan2(opposite, adjacent); // Get Radians for Atan2

        // Change back to degrees

        return radians * (180 / Math.PI);
    }
}
