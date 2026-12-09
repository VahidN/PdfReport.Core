using System.Drawing;
using iTextSharp.text;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Calendar;

/// <summary>
///     MonthCalendar's attributes
/// </summary>
public class CalendarAttributes
{
    /// <summary>
    ///     MonthCalendar's attributes.
    /// </summary>
    public CalendarAttributes()
    {
        RelativeColumnWidths =
        [
            1, 1, 1,
            1, 1, 1,
            1
        ];

        BorderColor = BaseColor.LightGray;
        GradientStartColor = new BaseColor(Color.LightGray.ToArgb());
        GradientEndColor = new BaseColor(Color.DarkGray.ToArgb());
        Padding = 5;
        UseLongDayNamesOfWeek = true;
        DayNamesRowBackgroundColor = new BaseColor(Color.WhiteSmoke.ToArgb());
    }

    /// <summary>
    ///     If true, splits rows that are forwarded to the next page but that still
    ///     don't fit because the row height exceeds the available page height.
    /// </summary>
    public bool SplitRows { get; set; }

    /// <summary>
    ///     BackgroundColor of the day names row.
    ///     Its default value is WhiteSmoke.
    /// </summary>
    public BaseColor DayNamesRowBackgroundColor { get; set; }

    /// <summary>
    ///     Description text's horizontal alignment
    /// </summary>
    public HorizontalAlignment DescriptionHorizontalAlignment { get; set; }

    /// <summary>
    ///     MonthCalendar's TablePadding.
    ///     Its default value is 5.
    /// </summary>
    public float Padding { get; set; }

    /// <summary>
    ///     Type of the in use calendar.
    /// </summary>
    public CalendarType CalendarType { get; set; }

    /// <summary>
    ///     This callback will be called before adding a cell to the table. It's useful for conditional formatting.
    /// </summary>
    public Action<MonthTableCell>? CellsCustomizer { get; set; }

    /// <summary>
    ///     Gradient's Start Color. Set it to null to make it disappear.
    ///     Its default value is LightGray.
    /// </summary>
    public BaseColor GradientStartColor { get; set; }

    /// <summary>
    ///     Gradient's End Color. Set it to null to make it disappear.
    ///     Its default value is DarkGray.
    /// </summary>
    public BaseColor GradientEndColor { get; set; }

    /// <summary>
    ///     MonthCalendar's border color.
    /// </summary>
    public BaseColor BorderColor { get; set; }

    /// <summary>
    ///     MonthCalendar's font.
    /// </summary>
    public required IPdfFont Font { get; set; }

    /// <summary>
    ///     Should I display "Sunday" or "Su"?
    ///     Its default value is true.
    /// </summary>
    public bool UseLongDayNamesOfWeek { get; set; }

    /// <summary>
    ///     Relative Column Widths of the MonthCalendar.
    ///     Its default value is new float[] { 1, 1, 1, 1, 1, 1, 1 };
    /// </summary>
    public float[]? RelativeColumnWidths { get; set; }
}
