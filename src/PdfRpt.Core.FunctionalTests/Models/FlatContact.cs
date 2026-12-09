namespace PdfRpt.Core.FunctionalTests.Models;

public class FlatContact
{
    public int Id { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public PhoneType PhoneType { get; set; }

    public required string AreaCode { get; set; }

    public required string PhoneNumber { get; set; }
}
