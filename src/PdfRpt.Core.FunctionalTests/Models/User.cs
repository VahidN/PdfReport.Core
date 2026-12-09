namespace PdfRpt.Core.FunctionalTests.Models;

public class User
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public long Balance { get; set; }

    public DateTime RegisterDate { get; set; }
}
