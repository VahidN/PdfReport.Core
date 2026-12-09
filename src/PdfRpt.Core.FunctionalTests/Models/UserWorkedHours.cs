namespace PdfRpt.Core.FunctionalTests.Models;

public class UserWorkedHours
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public int DayNumber { get; set; }

    public int Month { get; set; }

    public int Year { get; set; }

    public required string Description { get; set; }
}
