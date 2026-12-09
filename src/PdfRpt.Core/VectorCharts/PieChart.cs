using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.VectorCharts;

/// <summary>
///     Draws a PieChart.
/// </summary>
public class PieChart : IVectorChart
{
    private float _circleCenterX0;
    private float _circleCenterY0;
    private float _circleRadius;
    private float _endAngle;
    private float _initialChartHeight;
    private float _initialChartWidth;
    private float _labelRowsGap;
    private float _labelY;
    private float _startAngle;
    private PdfTemplate? _template;

    /// <summary>
    ///     PieChart's area background color. Its default value is BaseColor.GRAY.
    /// </summary>
    public BaseColor BackgroundColor { get; set; } = BaseColor.Gray;

    /// <summary>
    ///     PieChart's area border color. Its default value is BaseColor.DARK_GRAY.
    /// </summary>
    public BaseColor BorderColor { get; set; } = BaseColor.DarkGray;

    /// <summary>
    ///     Label's bullet height. Its default value is 7.
    /// </summary>
    public float BulletHeight { get; set; } = 7;

    /// <summary>
    ///     Label's bullet width. Its default value is 7.
    /// </summary>
    public float BulletWidth { get; set; } = 7;

    /// <summary>
    ///     Drawing canvas
    /// </summary>
    public required PdfContentByte ContentByte { get; set; }

    /// <summary>
    ///     RTL or LTR. Its default value is LTR.
    /// </summary>
    public PdfRunDirection Direction { get; set; } = PdfRunDirection.LeftToRight;

    /// <summary>
    ///     PieChart's Margin from the edges. Its default value is 10.
    /// </summary>
    public float Margin { get; set; } = 10;

    /// <summary>
    ///     Labels font. Use GenericFontProvider class to initialize it.
    /// </summary>
    public required IPdfFont PdfFont { get; set; }

    /// <summary>
    ///     PieChart's Radius. Its default value is 50f.
    /// </summary>
    public float Radius { get; set; } = 50f;

    /// <summary>
    ///     Segments of PieChart to draw.
    /// </summary>
    public required IEnumerable<PieChartSegment> Segments { get; set; }

    // Public Methods

    /// <summary>
    ///     Draws a PieChart.
    ///     This method returns a vector image which can be painted on a table's cell or part of a page.
    /// </summary>
    /// <returns>An instance of iTextSharp.text.pdf.Image</returns>
    public Image Draw()
    {
        sanityCheck();
        calculateSegmentsAngles();
        initValues();
        createTemplate();
        drawArea();
        drawCircle();
        drawSegments();
        restoreStates();

        return Image.GetInstance(_template);
    }

    // Private Methods

    private void calculateSegmentsAngles()
    {
        var total = Segments.Sum(x => x.Value);

        foreach (var segment in Segments)
        {
            segment.Angle = (float)(segment.Value * 360 / total);
        }
    }

    private void createTemplate()
    {
        ContentByte.SaveState();
        _template = ContentByte.CreateTemplate(_initialChartWidth, _initialChartHeight);
        _template.SaveState();
    }

    private void drawArea()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null.");
        }

        _template.SetColorStroke(BorderColor);
        _template.SetColorFill(BackgroundColor);

        _template.Rectangle(x: 0, y: 0, _template.Width,
            _template.Height);

        _template.FillStroke();
    }

    private void drawCircle()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null.");
        }

        _template.SetLineWidth(value: 1f);
        _template.Circle(_circleCenterX0, _circleCenterY0, _circleRadius);

        _template.SetColorStroke(BaseColor.Gray);
        _template.Stroke();
        _template.SetLineWidth(value: 0f);
    }

    private void drawLabel(PieChartSegment segment)
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null.");
        }

        _template.SetColorStroke(segment.Color);
        _template.SetColorFill(segment.Color);

        _template.Rectangle(_circleCenterX0 + Radius + Margin, _labelY, BulletWidth,
            BulletHeight);

        _template.FillStroke();

        ColumnText.ShowTextAligned(_template, Element.ALIGN_LEFT, PdfFont.FontSelector.Process(segment.Label),
            _circleCenterX0 + Radius + (2 * Margin), _labelY, rotation: 0,
            (int)Direction, arabicOptions: 0);

        _labelY -= _labelRowsGap;
    }

    private void drawSegment(PieChartSegment segment)
    {
        var x1OnCircle = (float)(_circleCenterX0 + (Radius * Math.Cos(_startAngle * Math.PI / 180)));
        var y1OnCircle = (float)(_circleCenterY0 + (Radius * Math.Sin(_startAngle * Math.PI / 180)));
        _endAngle += segment.Percentage <= 50 ? segment.Angle : 180;
        var x2 = (float)(_circleCenterX0 + (Radius * Math.Cos(_endAngle * Math.PI / 180)));
        var y2 = (float)(_circleCenterY0 + (Radius * Math.Sin(_endAngle * Math.PI / 180)));

        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null.");
        }

        //draw the triangle within the circle
        _template.SetColorStroke(segment.Color);
        _template.SetColorFill(segment.Color);
        _template.MoveTo(_circleCenterX0, _circleCenterY0);
        _template.LineTo(x1OnCircle, y1OnCircle);
        _template.LineTo(x2, y2);
        _template.LineTo(_circleCenterX0, _circleCenterY0);
        _template.FillStroke();

        //draw the arc
        _template.Arc(_circleCenterX0 - Radius, _circleCenterY0 - Radius, _circleCenterX0 + Radius,
            _circleCenterY0 + Radius, _startAngle, segment.Percentage <= 50 ? segment.Angle : 180);

        _template.FillStroke();
    }

    private void drawSegments()
    {
        foreach (var segment in Segments)
        {
            drawLabel(segment);

            if (segment.Percentage.ApproxEquals(f2: 0))
            {
                continue;
            }

            drawSegment(segment);
            drawWideSegment(segment);

            _startAngle += segment.Angle;
        }
    }

    private void drawWideSegment(PieChartSegment segment)
    {
        if (!(segment.Percentage > 50))
        {
            return;
        }

        var triangleX1OnCircle = (float)(_circleCenterX0 + (Radius * Math.Cos((_startAngle + 180) * Math.PI / 180)));
        var triangleY1OnCircle = (float)(_circleCenterY0 + (Radius * Math.Sin((_startAngle + 180) * Math.PI / 180)));

        _endAngle += segment.Angle - 180;
        var triangleX2OnCircle = (float)(_circleCenterX0 + (Radius * Math.Cos(_endAngle * Math.PI / 180)));
        var triangleY2OnCircle = (float)(_circleCenterY0 + (Radius * Math.Sin(_endAngle * Math.PI / 180)));

        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null.");
        }

        _template.SetColorStroke(segment.Color);
        _template.SetColorFill(segment.Color);

        //draw the triangle within the circle
        _template.MoveTo(_circleCenterX0, _circleCenterY0);
        _template.LineTo(triangleX1OnCircle, triangleY1OnCircle);
        _template.LineTo(triangleX2OnCircle, triangleY2OnCircle);
        _template.LineTo(_circleCenterX0, _circleCenterY0);
        _template.FillStroke();

        //draw the arc
        _template.Arc(_circleCenterX0 - Radius, _circleCenterY0 - Radius, _circleCenterX0 + Radius,
            _circleCenterY0 + Radius, _startAngle + 180, segment.Angle - 180);

        _template.FillStroke();
    }

    private float getMaxTextHeight()
    {
        var segment = Segments.OrderByDescending(x => x.Label.Length).First();
        var firstFont = PdfFont.Fonts[index: 0];
        var baseFont = firstFont.BaseFont;
        var ascend = baseFont.GetAscentPoint(segment.Label, PdfFont.Size);
        var descend = baseFont.GetDescentPoint(segment.Label, PdfFont.Size);
        var maxTextHeight = ascend - descend;

        if (maxTextHeight.ApproxEquals(f2: 0))
        {
            throw new InvalidOperationException($"maxTextHeight with {firstFont.Familyname} is zero.");
        }

        return maxTextHeight;
    }

    private float getMaxTextWidth()
    {
        var segment = Segments.OrderByDescending(x => x.Label.Length).First();

        return PdfFont.Fonts[index: 0].BaseFont.GetWidthPoint(segment.Label, PdfFont.Size);
    }

    private void initValues()
    {
        _startAngle = 0;
        _endAngle = 0;

        _circleRadius = Radius + 0.5f;
        _circleCenterX0 = _circleRadius + Margin;

        _labelRowsGap = getMaxTextHeight() * 1.5f;
        _labelY = (Segments.Count() * _labelRowsGap) + (2 * Margin);

        _initialChartWidth = getMaxTextWidth() + _circleCenterX0 + Radius + Margin + BulletWidth + (2 * Margin);

        _initialChartHeight = _labelY + (2 * Margin);
        var circleHeight = (2 * _circleRadius) + (2 * Margin);

        if (circleHeight > _initialChartHeight)
        {
            _initialChartHeight = circleHeight;
        }

        _circleCenterY0 = _initialChartHeight / 2;
    }

    private void restoreStates()
    {
        if (_template is null)
        {
            throw new InvalidOperationException(message: "_template is null.");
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

        if (Segments is null)
        {
            throw new InvalidOperationException(message: "`Segments` is null.");
        }

        if (!Segments.Any())
        {
            throw new InvalidOperationException(message: "There is no PieChartSegment to draw.");
        }
    }
}
