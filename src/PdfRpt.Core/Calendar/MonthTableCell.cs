using iTextSharp.text.pdf;

namespace PdfRpt.Core.Calendar;

/// <summary>
///     Represents a MonthCalendar's cell.
/// </summary>
public class MonthTableCell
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
    ///     Each cell of the calendar is composed of NumberCell and DescriptionCell.
    /// </summary>
    public required PdfPCell NumberCell { get; set; }

    /// <summary>
    ///     Each cell of the calendar is composed of NumberCell and DescriptionCell.
    ///     It can be null.
    /// </summary>
    public PdfPCell? DescriptionCell { get; set; }
}
