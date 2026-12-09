using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public static class SessionsDataSource
{
    public static IList<WeekClassSessions> CreateSessions()
    {
        var dataSource = new List<WeekClassSessions>();

        for (var i = 0; i < 10; i++)
        {
            for (var w = 0; w < 17; w++)
            {
                var row = new WeekClassSessions
                {
                    ClassName = string.Create(CultureInfo.InvariantCulture, $"Class {i}"),
                    IsSelected = w % 2 == 0,
                    WeekNumber = w + 1,
                    WeekTitle = string.Create(CultureInfo.InvariantCulture, $"Week {w + 1}"),
                    WD0 = createCell(w + 1, day: 0),
                    WD1 = createCell(w + 1, day: 1),
                    WD2 = createCell(w + 1, day: 2),
                    WD3 = createCell(w + 1, day: 3),
                    WD4 = createCell(w + 1, day: 4),
                    WD5 = createCell(w + 1, day: 5),
                    WD6 = createCell(w + 1, day: 6)
                };

                dataSource.Add(row);
            }
        }

        return dataSource;
    }

    private static ClassSession createCell(int weekNumber, int day)
    {
        var minuteSum = new Random().Next(minValue: 45, maxValue: 120);

        return new ClassSession
        {
            DayNumber = day,
            HasSession = true,
            Percent = minuteSum * 100 / 720,
            Date = DateTime.Now.AddDays(day),
            WeekNumber = weekNumber + 1
        };
    }
}
