using System.Drawing;
using iTextSharp.text;

namespace PdfRpt.Core.VectorCharts;

/// <summary>
///     Represents a PieChart's segment data
/// </summary>
public class PieChartSegment
{
    /// <summary>
    ///     ctor.
    /// </summary>
    /// <param name="value">Value of the chart's segment.</param>
    /// <param name="color">Color of the segment.</param>
    /// <param name="label">Label of the segment.</param>
    public PieChartSegment(double value, BaseColor color, string label)
    {
        Value = value;
        Label = label;
        Color = color;
    }

    /// <summary>
    ///     ctor.
    /// </summary>
    /// <param name="value">Value of the chart's segment.</param>
    /// <param name="color">Color of the segment.</param>
    /// <param name="label">Label of the segment.</param>
    public PieChartSegment(double value, Color color, string label)
    {
        Value = value;
        Label = label;
        Color = new BaseColor(color.ToArgb());
    }

    /// <summary>
    ///     Value of the chart's segment.
    /// </summary>
    public double Value { get; set; }

    /// <summary>
    ///     Label of the segment.
    /// </summary>
    public string Label { get; set; }

    /// <summary>
    ///     Color of the segment.
    /// </summary>
    public BaseColor? Color { get; set; }

    /// <summary>
    ///     Segment's angle.
    /// </summary>
    internal float Angle { get; set; }

    /// <summary>
    ///     PieChart's Percentage
    /// </summary>
    internal float Percentage => Angle * 100 / 360;
}
