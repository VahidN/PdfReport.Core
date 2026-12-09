using System.Collections;
using PdfRpt.Core.DataSources;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public class PunchOutTimePivot
{
    private int _i;
    private int _idx;
    private int _lastId;

    private string getHeader(int id)
    {
        if (_lastId != id)
        {
            _i = 0;
            _lastId = id;
            _idx = 0;
        }

        if (_i++ % 2 == 0)
        {
            return string.Create(CultureInfo.InvariantCulture, $"In {_i - _idx}"); //in
        }

        _idx++;

        return string.Create(CultureInfo.InvariantCulture, $"Out {_i - _idx}"); //out
    }

    private static string calculateWorkedHours(List<DateTime>? hoursList)
    {
        if (hoursList is null || hoursList.Count == 0)
        {
            return "00:00";
        }

        if (hoursList.Count % 2 != 0)
        {
            return "00:00"; //it's not balanced
        }

        var min = 0;
        var i = 0;

        foreach (var item in hoursList)
        {
            var sign = 1;

            if (i % 2 == 0)
            {
                sign *= -1;
            }

            min += sign * item.Hour * 60;
            min += sign * item.Minute;

            i++;
        }

        var hours = min / 60;
        var minutes = min - (hours * 60);

        return string.Create(CultureInfo.InvariantCulture, $"{hours:00}:{minutes:00}");
    }

    private static string getCellValue(PunchOutTimeRecord record)
        => string.Create(CultureInfo.InvariantCulture, $"{record.LogTime.Hour:00}:{record.LogTime.Minute:00}");

    public IEnumerable GetLogTimesPivotList()
    {
        var list = PunchOutTimeSampleDataSource.GetLogTimesList().OrderBy(x => x.LogTime).ThenBy(x => x.Id);

        return list.Pivot(x => new
        {
            x.Id,
            Name = x.EmployeeName,
            Date = string.Create(CultureInfo.InvariantCulture, $"{x.LogTime.Year}/{x.LogTime.Month}/{x.LogTime.Day}")
        }, x1 => getHeader(x1.Id), x2 => getCellValue(x2.First()), x3 => new
        {
            WorkedHours = calculateWorkedHours([.. x3.Select(x => x.LogTime)])
        });
    }
}
