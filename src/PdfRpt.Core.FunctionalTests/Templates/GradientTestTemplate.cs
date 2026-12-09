using System.Drawing;
using iTextSharp.text;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FunctionalTests.Templates;

public class GradientTestTemplate : ITableTemplate
{
    public HorizontalAlignment HeaderHorizontalAlignment => HorizontalAlignment.Center;

    public BaseColor AlternatingRowBackgroundColor => new(Color.WhiteSmoke.ToArgb());

    public BaseColor CellBorderColor => new(Color.LightGray.ToArgb());

    public IList<BaseColor?>? HeaderBackgroundColor => new List<BaseColor?>
    {
        new(ColorTranslator.FromHtml(htmlColor: "#990000").ToArgb()),
        new(ColorTranslator.FromHtml(htmlColor: "#e80000").ToArgb())
    };

    public BaseColor? RowBackgroundColor => null;

    public IList<BaseColor?>? PreviousPageSummaryRowBackgroundColor => new List<BaseColor?>
    {
        new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
        new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
    };

    public IList<BaseColor?>? SummaryRowBackgroundColor => new List<BaseColor?>
    {
        new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
        new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
    };

    public IList<BaseColor?>? PageSummaryRowBackgroundColor => new List<BaseColor?>
    {
        new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
        new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
    };

    public BaseColor AlternatingRowFontColor => new(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb());

    public BaseColor HeaderFontColor => new(Color.White.ToArgb());

    public BaseColor RowFontColor => new(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb());

    public BaseColor PreviousPageSummaryRowFontColor => new(Color.Black.ToArgb());

    public BaseColor SummaryRowFontColor => new(Color.Black.ToArgb());

    public BaseColor PageSummaryRowFontColor => new(Color.Black.ToArgb());

    public bool ShowGridLines => true;
}
