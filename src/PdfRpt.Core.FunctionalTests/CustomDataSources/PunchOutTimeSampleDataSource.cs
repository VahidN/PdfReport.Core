using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public static class PunchOutTimeSampleDataSource
{
    public static IList<PunchOutTimeRecord> GetLogTimesList()
        => new List<PunchOutTimeRecord>
        {
            /* ------------------- Emp 1 ------------------- */
            new() /* ------ In ------ */
            {
                Id = 1,
                EmployeeName = "Emp 1",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 8, minute: 9, second: 0)
            },
            new() /* ------ Out ------ */
            {
                Id = 1,
                EmployeeName = "Emp 1",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 10, minute: 10, second: 0)
            },
            new() /* ------ In ------ */
            {
                Id = 1,
                EmployeeName = "Emp 1",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 11, minute: 2, second: 0)
            },
            new() /* ------ Out ------ */
            {
                Id = 1,
                EmployeeName = "Emp 1",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 14, minute: 20, second: 0)
            },
            new() /* ------ In ------ */
            {
                Id = 1,
                EmployeeName = "Emp 1",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 16, minute: 30, second: 0)
            },
            new() /* ------ Out ------ */
            {
                Id = 1,
                EmployeeName = "Emp 1",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 18, minute: 9, second: 0)
            },

            /* ------------------- Emp 2 ------------------- */
            new() /* ------ In ------ */
            {
                Id = 2,
                EmployeeName = "Emp 2",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 7, minute: 30, second: 0)
            },
            new() /* ------ Out ------ */
            {
                Id = 2,
                EmployeeName = "Emp 2",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 9, minute: 10, second: 0)
            },
            new() /* ------ In ------ */
            {
                Id = 2,
                EmployeeName = "Emp 2",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 10, minute: 52, second: 0)
            },
            new() /* ------ Out ------ */
            {
                Id = 2,
                EmployeeName = "Emp 2",
                LogTime = new DateTime(year: 2011, month: 12, day: 5,
                    hour: 16, minute: 20, second: 0)
            },

            /* ------------------- Emp 1 ------------------- */
            new() /* ------ In ------ */
            {
                Id = 1,
                EmployeeName = "Emp 1",
                LogTime = new DateTime(year: 2011, month: 12, day: 6,
                    hour: 8, minute: 10, second: 0)
            },
            new() /* ------ Out ------ */
            {
                Id = 1,
                EmployeeName = "Emp 1",
                LogTime = new DateTime(year: 2011, month: 12, day: 6,
                    hour: 17, minute: 10, second: 0)
            },

            /* ------------------- Emp 2 ------------------- */
            new() /* ------ In ------ */
            {
                Id = 2,
                EmployeeName = "Emp 2",
                LogTime = new DateTime(year: 2011, month: 12, day: 6,
                    hour: 7, minute: 35, second: 0)
            },
            new() /* ------ Out ------ */
            {
                Id = 2,
                EmployeeName = "Emp 2",
                LogTime = new DateTime(year: 2011, month: 12, day: 6,
                    hour: 7, minute: 55, second: 0)
            },
            new() /* ------ In ------ */
            {
                Id = 2,
                EmployeeName = "Emp 2",
                LogTime = new DateTime(year: 2011, month: 12, day: 6,
                    hour: 8, minute: 55, second: 0)
            },
            new() /* ------ Out ------ */
            {
                Id = 2,
                EmployeeName = "Emp 2",
                LogTime = new DateTime(year: 2011, month: 12, day: 6,
                    hour: 18, minute: 20, second: 0)
            }
        };
}
