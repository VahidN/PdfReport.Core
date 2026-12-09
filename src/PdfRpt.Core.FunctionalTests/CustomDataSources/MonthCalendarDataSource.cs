using PdfRpt.Core.Calendar;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public static class MonthCalendarDataSource
{
    public static IList<UserMonthCalendar> CreateDataSource()
    {
        var usersWorkedHours = createUsersWorkedHours();

        // Mapping a list of normal Users WorkedHours to a list of Users + CalendarData
        return usersWorkedHours.GroupBy(x => new
            {
                x.Id,
                x.Name
            })
            .Select(x => new UserMonthCalendar
            {
                Id = x.Key.Id,
                Name = x.Key.Name,

                // Calendar's cell data type should be PdfRpt.Calendar.CalendarData
                MonthCalendarData = new CalendarData
                {
                    Year = x.First().Year,
                    Month = x.First().Month,
                    MonthDaysInfo = x.ToList()
                        .Select(y => new DayInfo
                        {
                            Description = y.Description,
                            ShowDescriptionInFooter = false,
                            DayNumber = y.DayNumber
                        })
                        .ToList()
                }
            })
            .ToList();
    }

    private static List<UserWorkedHours> createUsersWorkedHours()
    {
        var usersWorkedHours = new List<UserWorkedHours>();

        for (var i = 1; i < 11; i++)
        {
            for (var j = 1; j < 28; j++)
            {
                usersWorkedHours.Add(new UserWorkedHours
                {
                    Id = i,
                    Name = string.Create(CultureInfo.InvariantCulture, $"User {i}"),
                    Year = DateTime.Now.Year,
                    Month = i,
                    DayNumber = j,
                    Description = i % 2 == 0 ? "05:00" : "08:00"
                });
            }
        }

        return usersWorkedHours;
    }
}
