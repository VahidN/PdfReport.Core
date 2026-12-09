namespace PdfRpt.Core.FunctionalTests.Models;

public class StudentGrade
{
    public int StudentId { get; set; }

    public required string StudentName { get; set; }

    public float Grade { get; set; }

    public required string ClassName { get; set; }

    public required string Notes { get; set; }
}
