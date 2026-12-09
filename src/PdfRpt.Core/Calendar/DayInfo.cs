namespace PdfRpt.Core.Calendar;

/// <summary>
///     Defines associated description of a MonthCalendar's day.
/// </summary>
[DebuggerDisplay(value: "{DayNumber}-{Month}-{Year}-{Description}-{ShowDescriptionInFooter}")]
public class DayInfo
{
    /// <summary>
    ///     MonthCalendar's day number.
    ///     It will be interpreted based on the CalendarType's value.
    /// </summary>
    public int DayNumber { get; set; }

    /// <summary>
    ///     MonthCalendar's month number.
    ///     It will be interpreted based on the CalendarType's value.
    /// </summary>
    public int Month { get; set; }

    /// <summary>
    ///     MonthCalendar's year number.
    ///     It will be interpreted based on the CalendarType's value.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    ///     A text to show.
    ///     Each day can have multiple DayInfo's.
    /// </summary>
    public required string Description { get; set; }

    /// <summary>
    ///     If true, the Description will be displayed in the footer of the MonthCalendar,
    ///     instead of displaying it in the associated cell.
    /// </summary>
    public bool ShowDescriptionInFooter { get; set; }
}
