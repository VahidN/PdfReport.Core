using System.Collections;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public static class ExpenseDataSource
{
    public static IList<Expense> ExpensesDataSource()
        =>
        [
            new()
            {
                Date = new DateTime(year: 2011, month: 11, day: 1),
                Department = "Computer",
                Expenses = 100
            },
            new()
            {
                Date = new DateTime(year: 2011, month: 11, day: 1),
                Department = "Math",
                Expenses = 200
            },
            new()
            {
                Date = new DateTime(year: 2011, month: 11, day: 1),
                Department = "Physics",
                Expenses = 150
            },
            new()
            {
                Date = new DateTime(year: 2011, month: 10, day: 1),
                Department = "Computer",
                Expenses = 75
            },
            new()
            {
                Date = new DateTime(year: 2011, month: 10, day: 1),
                Department = "Math",
                Expenses = 150
            },
            new()
            {
                Date = new DateTime(year: 2011, month: 10, day: 1),
                Department = "Physics",
                Expenses = 130
            },
            new()
            {
                Date = new DateTime(year: 2011, month: 9, day: 1),
                Department = "Computer",
                Expenses = 90
            },
            new()
            {
                Date = new DateTime(year: 2011, month: 9, day: 1),
                Department = "Math",
                Expenses = 95
            },
            new()
            {
                Date = new DateTime(year: 2011, month: 9, day: 1),
                Department = "Physics",
                Expenses = 100
            }
        ];

    public static IList ExpensesCrossTabList()
        => ExpensesDataSource()
            .GroupBy(t => new
            {
                t.Date.Year,
                t.Date.Month
            })
            .Select(myGroup => new
            {
                myGroup.Key.Year,
                myGroup.Key.Month,
                ComputerDepartment = myGroup.Where(x => x.Department == "Computer").Sum(x => x.Expenses),
                MathDepartment = myGroup.Where(x => x.Department == "Math").Sum(x => x.Expenses),
                PhysicsDepartment = myGroup.Where(x => x.Department == "Physics").Sum(x => x.Expenses),
                Total = myGroup.Sum(x => x.Expenses)
            })
            .ToList();
}
