namespace PdfRpt.Core.FunctionalTests.Models;

public class UserTask
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public int PercentCompleted { get; set; }

    public bool IsActive { get; set; }

    public User? Assignee { get; set; }
}
