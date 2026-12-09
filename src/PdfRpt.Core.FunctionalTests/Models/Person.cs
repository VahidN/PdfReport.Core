namespace PdfRpt.Core.FunctionalTests.Models;

public class Person
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string LastName { get; set; }

    public CustomerType Type { get; set; }

    public IList<Phone> Phones { get; set; } = [];
}
