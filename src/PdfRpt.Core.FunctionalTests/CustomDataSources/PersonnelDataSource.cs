using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public static class PersonnelDataSource
{
    public static IList<PersonInfo> CreatePersonnelList()
        => new List<PersonInfo>
        {
            new()
            {
                Id = 1,
                Name = "Edward",
                DateOfBirth = new DateTime(year: 1900, month: 1, day: 1),
                DateOfDeath = new DateTime(year: 1990, month: 10, day: 15),
                JobTitle = JobTitle.ChiefInformationOfficer,
                Salary = 5000
            },
            new()
            {
                Id = 2,
                Name = "Margaret",
                DateOfBirth = new DateTime(year: 1950, month: 2, day: 9),
                DateOfDeath = null,
                JobTitle = JobTitle.AnalystProgrammer,
                Salary = 4000
            },
            new()
            {
                Id = 3,
                Name = "Grant",
                DateOfBirth = new DateTime(year: 1975, month: 6, day: 13),
                DateOfDeath = null,
                JobTitle = JobTitle.Programmer,
                Salary = 3500
            }
        };
}
