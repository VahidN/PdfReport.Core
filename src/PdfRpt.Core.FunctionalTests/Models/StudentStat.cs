namespace PdfRpt.Core.FunctionalTests.Models;

public class StudentStat
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public DateTime Date { get; set; }

    public bool IsPresent { get; set; }
}
