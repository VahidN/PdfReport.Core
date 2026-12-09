namespace PdfRpt.Core.FunctionalTests.Models;

public class PunchOutTimeRecord
{
    public int Id { get; set; }

    public required string EmployeeName { get; set; }

    public DateTime LogTime { get; set; }
}
