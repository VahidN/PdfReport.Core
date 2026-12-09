namespace PdfRpt.Core.FunctionalTests.Models;

public class AcroFormModel
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string LastName { get; set; }

    public int Age { get; set; }

    public required string Gender { get; set; }
}
