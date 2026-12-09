using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using Image = iTextSharp.text.Image;

namespace PdfRpt.Core.VectorCharts;

/// <summary>
///     Draws a Vertical BarChart.
/// </summary>
public class VerticalBarChart : IVectorChart
{
    private float _chartWidth;
    private float _leftMargin;
    private BarChartItem? _maxValueItem;
    private PdfTemplate? _template;

    /// <summary>
    ///     Vertical BarChart
    /// </summary>
    public VerticalBarChart() => setDefaults();

    /// <summary>
    ///     Its default value is BaseColor.YELLOW
    /// </summary>
    public BaseColor? AxisLineColor { get; set; }

    /// <summary>
    ///     Its default value is 1.
    /// </summary>
    public float AxisLineWidth { get; set; }

    /// <summary>
    ///     BarChart's area background color. Its default value is BaseColor.GRAY.
    /// </summary>
    public BaseColor? BackgroundColor { get; set; }

    /// <summary>
    ///     Its default value is 10.
    /// </summary>
    public float BarWidth { get; set; }

    /// <summary>
    ///     BarChart's area border color. Its default value is BaseColor.DARK_GRAY.
    /// </summary>
    public BaseColor? BorderColor { get; set; }

    /// <summary>
    ///     Its default value is 50.
    /// </summary>
    public float BottomMargin { get; set; }

    /// <summary>
    ///     Its default value is 200.
    /// </summary>
    public float ChartHeight { get; set; }

    /// <summary>
    ///     Drawing canvas
    /// </summary>
    public required PdfContentByte ContentByte { get; set; }

    /// <summary>
    ///     RTL or LTR. Its default value is LTR.
    /// </summary>
    public PdfRunDirection Direction { get; set; }

    /// <summary>
    ///     Its default value is LightGray.
    /// </summary>
    public BaseColor? HorizontalGridColor { get; set; }

    /// <summary>
    ///     Its default value is 0.4f
    /// </summary>
    public float HorizontalLineWidth { get; set; }

    /// <summary>
    ///     Segments of BarChart to draw.
    /// </summary>
    public required IEnumerable<BarChartItem> Items { get; set; }

    /// <summary>
    ///     BarChart's Margin from the edges. Its default value is 10.
    /// </summary>
    public float Margin { get; set; }

    /// <summary>
    ///     Labels font. Use GenericFontProvider class to initialize it.
    /// </summary>
    public required IPdfFont PdfFont { get; set; }

    /// <summary>
    ///     Set the scale factor for y-axis marker.
    ///     Its default value is 10.
    /// </summary>
    public float ScaleFactor { get; set; }

    /// <summary>
    ///     Its default value is 10.
    /// </summary>
    public float SpaceBetweenBars { get; set; }

    /// <summary>
    ///     Its default value is BaseColor.DARK_GRAY.
    /// </summary>
    public BaseColor? VerticalBarBorderColor { get; set; }

    /// <summary>
    ///     Its default value is 0.4f
    /// </summary>
    public float VerticalBarBorderLineWidth { get; set; }

    /// <summary>
    ///     Its default value is -60.
    ///     After changing this value, you need to set XAxisLabelXLocationDelta and XAxisLabelYLocation too.
    /// </summary>
    public float XAxisLabelRotation { get; set; }

    /// <summary>
    ///     Its default value is 0.
    /// </summary>
    public float XAxisLabelXLocationDelta { get; set; }

    /// <summary>
    ///     Its default value is (BottomMargin + Margin - 4).
    /// </summary>
    public float XAxisLabelYLocation { get; set; }

    // Public Methods

    /// <summary>
    ///     Draws a Vertical BarChart.
    ///     This method returns a vector image which can be painted on a table's cell or part of a page.
    /// </summary>
    /// <returns>An instance of iTextSharp.text.pdf.Image</returns>
    public Image Draw()
    {
        sanityCheck();
        initValues();
        createTemplate();
        drawArea();
        drawXYAxis();
        drawSegments();
        restoreStates();

        return Image.GetInstance(_template);
    }

    // Private Methods

    private void addMarkerLineToChart(float y1)
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is not set.");
        }

        _template.SetLineWidth(HorizontalLineWidth);
        _template.SetColorStroke(HorizontalGridColor);
        _template.MoveTo(Margin + _leftMargin, y1);
        _template.LineTo(Margin + _leftMargin - 4, y1);
        _template.Stroke();
    }

    private void addMarkerTextToChart(float y1, double yAxisValue)
        => ColumnText.ShowTextAligned(_template, Element.ALIGN_LEFT,
            PdfFont.FontSelector.Process(yAxisValue.ToString(CultureInfo.InvariantCulture)), Margin, y1 - 2,
            rotation: 0, (int)Direction, arabicOptions: 0);

    private void createTemplate()
    {
        ContentByte.SaveState();
        _template = ContentByte.CreateTemplate(_chartWidth, ChartHeight);
        ChartHeight -= Margin;
        _template.SaveState();
    }

    private void drawArea()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is not set.");
        }

        _template.SetColorStroke(BorderColor);
        _template.SetColorFill(BackgroundColor);

        _template.Rectangle(x: 0, y: 0, _template.Width,
            _template.Height);

        _template.FillStroke();
    }

    private void drawHorizontalGrid(float y1)
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is not set.");
        }

        _template.SetLineWidth(HorizontalLineWidth);
        _template.SetColorStroke(HorizontalGridColor);
        _template.MoveTo(Margin + _leftMargin, y1);
        _template.LineTo(_chartWidth - Margin, y1);
        _template.Stroke();
    }

    private void drawSegments()
    {
        var left = Margin + _leftMargin + 5f;

        foreach (var item in Items)
        {
            drawXAxisLabel(left, item);
            var barValue = drawVerticalBar(left, item);
            drawVerticalBarLabel(left, item, barValue);
            left = left + SpaceBetweenBars + BarWidth;
        }
    }

    private float drawVerticalBar(float left, BarChartItem item)
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is not set.");
        }

        if (_maxValueItem is null)
        {
            throw new InvalidOperationException(message: "_maxValueItem is not set.");
        }

        var barValue = (float)item.Value * 100f / (float)_maxValueItem.Value *
            (ChartHeight - BottomMargin - Margin - Margin) / 100f;

        _template.SetColorStroke(VerticalBarBorderColor);
        _template.SetLineWidth(VerticalBarBorderLineWidth);
        _template.SetColorFill(item.Color);

        _template.Rectangle(left, Margin + BottomMargin, BarWidth,
            barValue);

        _template.FillStroke();

        return barValue;
    }

    private void drawVerticalBarLabel(float left, BarChartItem item, float barValue)
    {
        var itemValueWidth = getTextWidth(item.Value.ToString(CultureInfo.InvariantCulture));
        left -= (itemValueWidth - BarWidth) / 2;

        ColumnText.ShowTextAligned(_template, Element.ALIGN_LEFT,
            PdfFont.FontSelector.Process(item.Value.ToString(CultureInfo.InvariantCulture)), left,
            barValue + Margin + BottomMargin + 1.2f, rotation: 0, (int)Direction,
            arabicOptions: 0);
    }

    private void drawXAxis()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is not set.");
        }

        _template.SetLineWidth(AxisLineWidth);
        _template.SetColorStroke(AxisLineColor);
        _template.MoveTo(Margin + _leftMargin, Margin + BottomMargin);
        _template.LineTo(_chartWidth - Margin, Margin + BottomMargin);
        _template.Stroke();
    }

    private void drawXAxisLabel(float left, BarChartItem item)
        => ColumnText.ShowTextAligned(_template, Element.ALIGN_LEFT, PdfFont.FontSelector.Process(item.Label),
            left + XAxisLabelXLocationDelta, XAxisLabelYLocation, XAxisLabelRotation,
            (int)Direction, arabicOptions: 0);

    private void drawXYAxis()
    {
        drawYAxis();
        drawXAxis();
    }

    private void drawYAxis()
    {
        if (_maxValueItem is null)
        {
            throw new InvalidOperationException(message: "_maxValueItem is not set.");
        }

        drawYAxisLine();

        // this value is used to increment the y-axis marker value.
        var yMarkerValue = (float)Math.Ceiling(_maxValueItem.Value / ScaleFactor);

        // get the scale based on the current max y value and other chart element area adjustments.
        var scale = yMarkerValue * 100f / (float)_maxValueItem.Value *
                    ((ChartHeight - Margin - Margin - BottomMargin) / 100f);

        var y1 = Margin + BottomMargin;

        double yAxisValue = 0;

        for (var i = 0; i <= ScaleFactor; i++)
        {
            addMarkerLineToChart(y1);
            drawHorizontalGrid(y1);
            addMarkerTextToChart(y1, yAxisValue);

            y1 += scale;
            yAxisValue += yMarkerValue;
        }
    }

    private void drawYAxisLine()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is not set.");
        }

        _template.SetLineWidth(AxisLineWidth);
        _template.SetColorStroke(AxisLineColor);
        _template.MoveTo(Margin + _leftMargin, Margin + BottomMargin);
        _template.LineTo(Margin + _leftMargin, ChartHeight - Margin);
        _template.Stroke();
    }

    private float getTextWidth(string text) => PdfFont.Fonts[index: 0].BaseFont.GetWidthPoint(text, PdfFont.Size);

    private void initValues()
    {
        _maxValueItem = Items.OrderByDescending(x => x.Value).First();
        var maxValueWidth = getTextWidth(_maxValueItem.Value.ToString(CultureInfo.InvariantCulture));
        _leftMargin = maxValueWidth + Margin;
        _chartWidth = _leftMargin + (Items.Count() * (SpaceBetweenBars + BarWidth)) + (2 * Margin);
    }

    private void restoreStates()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is not set.");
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

    private void setDefaults()
    {
        BarWidth = 10;
        Margin = 10;
        HorizontalGridColor = new BaseColor(Color.LightGray.ToArgb());
        SpaceBetweenBars = 10;
        BottomMargin = 50;
        Direction = PdfRunDirection.LeftToRight;
        BorderColor = BaseColor.DarkGray;
        BackgroundColor = BaseColor.Gray;
        ChartHeight = 200;
        AxisLineColor = BaseColor.Yellow;
        VerticalBarBorderColor = BaseColor.DarkGray;
        ScaleFactor = 10;
        AxisLineWidth = 1;
        HorizontalLineWidth = 0.4f;
        VerticalBarBorderLineWidth = 0.4f;
        XAxisLabelRotation = -60;
        XAxisLabelYLocation = BottomMargin + Margin - 4;
    }
}
