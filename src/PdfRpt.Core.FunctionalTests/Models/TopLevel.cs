namespace PdfRpt.Core.FunctionalTests.Models;

public class TopLevel
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string LastName { get; set; }

    public required NestedType NestedType { get; set; }
}
