using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using Image = iTextSharp.text.Image;

namespace PdfRpt.Core.VectorCharts;

/// <summary>
///     Draws a Horizontal BarChart.
/// </summary>
public class HorizontalBarChart : IVectorChart
{
    private float _bottomMargin;
    private float _chartHeight;
    private float _leftMargin;
    private BarChartItem? _maxValueItem;
    private float _maxValueWidth;
    private float _spaceBetweenBars;
    private PdfTemplate? _template;
    private float _textHeight;

    /// <summary>
    ///     Its default value is BaseColor.YELLOW
    /// </summary>
    public BaseColor AxisLineColor { get; set; } = BaseColor.Yellow;

    /// <summary>
    ///     Its default value is 1.
    /// </summary>
    public float AxisLineWidth { get; set; } = 1;

    /// <summary>
    ///     BarChart's area background color. Its default value is BaseColor.GRAY.
    /// </summary>
    public BaseColor BackgroundColor { get; set; } = BaseColor.Gray;

    /// <summary>
    ///     Its default value is 10.
    /// </summary>
    public float BarWidth { get; set; } = 10;

    /// <summary>
    ///     BarChart's area border color. Its default value is BaseColor.DARK_GRAY.
    /// </summary>
    public BaseColor BorderColor { get; set; } = BaseColor.DarkGray;

    /// <summary>
    ///     Its default value is 300.
    /// </summary>
    public float ChartWidth { get; set; } = 300;

    /// <summary>
    ///     Drawing canvas
    /// </summary>
    public required PdfContentByte ContentByte { get; set; }

    /// <summary>
    ///     RTL or LTR. Its default value is LTR.
    /// </summary>
    public PdfRunDirection Direction { get; set; } = PdfRunDirection.LeftToRight;

    /// <summary>
    ///     Its default value is BaseColor.DARK_GRAY.
    /// </summary>
    public BaseColor HorizontalBarBorderColor { get; set; } = BaseColor.DarkGray;

    /// <summary>
    ///     Its default value is 0.4f
    /// </summary>
    public float HorizontalBarBorderLineWidth { get; set; } = 0.4f;

    /// <summary>
    ///     Its default value is LightGray.
    /// </summary>
    public BaseColor HorizontalGridColor { get; set; } = new(Color.LightGray.ToArgb());

    /// <summary>
    ///     Its default value is 0.4f
    /// </summary>
    public float HorizontalLineWidth { get; set; } = 0.4f;

    /// <summary>
    ///     Segments of BarChart to draw.
    /// </summary>
    public required IEnumerable<BarChartItem> Items { get; set; }

    /// <summary>
    ///     BarChart's Margin from the edges. Its default value is 10.
    /// </summary>
    public float Margin { get; set; } = 10;

    /// <summary>
    ///     Labels font. Use GenericFontProvider class to initialize it.
    /// </summary>
    public required IPdfFont PdfFont { get; set; }

    /// <summary>
    ///     Set the scale factor for y-axis marker.
    ///     Its default value is 10.
    /// </summary>
    public float ScaleFactor { get; set; } = 10;

    // Public Methods

    /// <summary>
    ///     Draws a Horizontal BarChart.
    ///     This method returns a vector image which can be painted on a table's cell or part of a page.
    /// </summary>
    /// <returns>An instance of iTextSharp.text.pdf.Image</returns>
    public Image Draw()
    {
        sanityCheck();
        initValues();
        createTemplate();
        drawArea();
        drawSegments();
        drawXYAxis();
        restoreStates();

        return Image.GetInstance(_template);
    }

    // Private Methods

    private void addMarkerLineToChart(float x1)
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null");
        }

        _template.SetLineWidth(HorizontalLineWidth);
        _template.SetColorStroke(HorizontalGridColor);
        _template.MoveTo(x1, Margin + _bottomMargin);
        _template.LineTo(x1, Margin + _bottomMargin - 4);
        _template.Stroke();
    }

    private void addMarkerTextToChart(float x1, double xAxisValue)
    {
        var textWidth = getTextWidth(xAxisValue.ToString(CultureInfo.InvariantCulture));

        ColumnText.ShowTextAligned(_template, Element.ALIGN_LEFT,
            PdfFont.FontSelector.Process(xAxisValue.ToString(CultureInfo.InvariantCulture)), x1 - (textWidth / 2),
            _bottomMargin + Margin - _textHeight - 4, rotation: 0, (int)Direction,
            arabicOptions: 0);
    }

    private void createTemplate()
    {
        ContentByte.SaveState();
        _template = ContentByte.CreateTemplate(ChartWidth, _chartHeight);
        _chartHeight -= Margin;
        ChartWidth -= _maxValueWidth;
        _template.SaveState();
    }

    private void drawArea()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null");
        }

        _template.SetColorStroke(BorderColor);
        _template.SetColorFill(BackgroundColor);

        _template.Rectangle(x: 0, y: 0, _template.Width,
            _template.Height);

        _template.FillStroke();
    }

    private float drawHorizontalBar(float top, BarChartItem item)
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null");
        }

        if (_maxValueItem is null)
        {
            throw new InvalidOperationException(message: "_maxValueItem is null");
        }

        var barValue = (float)item.Value * 100f / (float)_maxValueItem.Value *
            (ChartWidth - _leftMargin - Margin - Margin) / 100f;

        _template.SetColorStroke(HorizontalBarBorderColor);
        _template.SetLineWidth(HorizontalBarBorderLineWidth);
        _template.SetColorFill(item.Color);

        _template.Rectangle(_leftMargin + Margin, top, barValue,
            BarWidth);

        _template.FillStroke();

        return barValue;
    }

    private void drawHorizontalLabel(float top, BarChartItem item, float barValue)
        => ColumnText.ShowTextAligned(_template, Element.ALIGN_LEFT,
            PdfFont.FontSelector.Process(item.Value.ToString(CultureInfo.InvariantCulture)),
            _leftMargin + Margin + barValue + 2, top + 2, rotation: 0,
            (int)Direction, arabicOptions: 0);

    private void drawSegments()
    {
        if (_maxValueItem is null)
        {
            throw new InvalidOperationException(message: "_maxValueItem is null");
        }

        // this value is used to increment the x-axis marker value.
        var xMarkerValue = (float)Math.Ceiling(_maxValueItem.Value / ScaleFactor);

        // get the scale based on the current max x value and other chart element area adjustments.
        var scale = xMarkerValue * 100f / (float)_maxValueItem.Value *
                    ((ChartWidth - _leftMargin - Margin - Margin) / 100f);

        var x1 = _leftMargin + Margin;

        double xAxisValue = 0;

        for (var i = 0; i <= ScaleFactor; i++)
        {
            addMarkerLineToChart(x1);
            drawVerticalGrid(x1);
            addMarkerTextToChart(x1, xAxisValue);

            x1 += scale;
            xAxisValue += xMarkerValue;
        }
    }

    private void drawVerticalGrid(float x1)
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null");
        }

        _template.SetLineWidth(HorizontalLineWidth);
        _template.SetColorStroke(HorizontalGridColor);
        _template.MoveTo(x1, _bottomMargin + Margin);
        _template.LineTo(x1, _chartHeight);
        _template.Stroke();
    }

    private void drawXAxis()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null");
        }

        _template.SetLineWidth(AxisLineWidth);
        _template.SetColorStroke(AxisLineColor);
        _template.MoveTo(Margin + _leftMargin, Margin + _bottomMargin);
        _template.LineTo(ChartWidth - Margin, Margin + _bottomMargin);
        _template.Stroke();
    }

    private void drawXYAxis()
    {
        drawYAxis();
        drawXAxis();
    }

    private void drawYAxis()
    {
        drawYAxisLine();

        var top = Margin + _bottomMargin + 5f;

        foreach (var item in Items)
        {
            drawYAxisLabel(top, item);
            var barValue = drawHorizontalBar(top, item);
            drawHorizontalLabel(top, item, barValue);
            top += _spaceBetweenBars + BarWidth;
        }
    }

    private void drawYAxisLabel(float top, BarChartItem item)
        => ColumnText.ShowTextAligned(_template, Element.ALIGN_LEFT, PdfFont.FontSelector.Process(item.Label),
            Margin, top + 2, rotation: 0,
            (int)Direction, arabicOptions: 0);

    private void drawYAxisLine()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null");
        }

        _template.SetLineWidth(AxisLineWidth);
        _template.SetColorStroke(AxisLineColor);
        _template.MoveTo(Margin + _leftMargin, Margin + _bottomMargin);
        _template.LineTo(Margin + _leftMargin, _chartHeight);
        _template.Stroke();
    }

    private float getTextHeight(string text)
    {
        var baseFont = PdfFont.Fonts[index: 0].BaseFont;
        var ascend = baseFont.GetAscentPoint(text, PdfFont.Size);
        var descend = baseFont.GetDescentPoint(text, PdfFont.Size);

        return ascend - descend;
    }

    private float getTextWidth(string text) => PdfFont.Fonts[index: 0].BaseFont.GetWidthPoint(text, PdfFont.Size);

    private void initValues()
    {
        _maxValueItem = Items.OrderByDescending(x => x.Value).First();
        var maxLabelLengthItem = Items.OrderByDescending(x => x.Label.Length).First();
        _maxValueWidth = getTextWidth(_maxValueItem.Value.ToString(CultureInfo.InvariantCulture));

        var maxLabelLengthItemWidth = getTextWidth(maxLabelLengthItem.Label);
        _leftMargin = maxLabelLengthItemWidth + Margin;

        _textHeight = getTextHeight(maxLabelLengthItem.Label);
        _spaceBetweenBars = _textHeight * 0.7f;
        _bottomMargin = _textHeight;
        _chartHeight = _bottomMargin + (2 * Margin) + (Items.Count() * (_spaceBetweenBars + BarWidth));
    }

    private void restoreStates()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null");
        }

        _template.RestoreState();
        ContentByte.RestoreState();
    }

    private void sanityCheck()
    {
        if (PdfFont is null)
        {
            throw new InvalidOperationException(message: "`PdfFont` is null.");
        }

        if (ContentByte is null)
        {
            throw new InvalidOperationException(message: "`ContentByte` is null.");
        }

        if (Items is null)
        {
            throw new InvalidOperationException(message: "`Items` is null.");
        }

        if (!Items.Any())
        {
            throw new InvalidOperationException(message: "There is no BarChartItem to draw.");
        }
    }
}
