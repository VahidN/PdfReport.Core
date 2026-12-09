namespace PdfRpt.Core.FunctionalTests.Models;

public class ClassSession
{
    public int DayNumber { get; set; }

    public int WeekNumber { get; set; }

    public bool HasSession { get; set; }

    public int Percent { get; set; }

    public string? Text { get; set; }

    public DateTime Date { get; set; }
}
