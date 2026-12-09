using PdfRpt.Core.Calendar;

namespace PdfRpt.Core.FunctionalTests.Models;

public class UserMonthCalendar
{
    public int Id { get; set; }

    public required string Name { get; set; }

    // Calendar's cell data type should be CalendarData
    public required CalendarData MonthCalendarData { get; set; }
}
