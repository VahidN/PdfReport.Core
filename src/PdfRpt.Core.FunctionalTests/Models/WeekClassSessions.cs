namespace PdfRpt.Core.FunctionalTests.Models;

public class WeekClassSessions
{
    public bool IsSelected { get; set; }

    public required string ClassName { get; set; }

    public int WeekNumber { get; set; }

    public required string WeekTitle { get; set; }

    public required ClassSession WD0 { get; set; }

    public required ClassSession WD1 { get; set; }

    public required ClassSession WD2 { get; set; }

    public required ClassSession WD3 { get; set; }

    public required ClassSession WD4 { get; set; }

    public required ClassSession WD5 { get; set; }

    public required ClassSession WD6 { get; set; }
}
