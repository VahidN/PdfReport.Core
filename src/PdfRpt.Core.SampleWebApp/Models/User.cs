namespace PdfRpt.Core.SampleWebApp.Models;

public class User
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string LastName { get; set; }

    public long Balance { get; set; }

    public DateTime RegisterDate { get; set; }
}
