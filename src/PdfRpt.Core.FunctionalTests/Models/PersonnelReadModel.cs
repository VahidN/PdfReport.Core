namespace PdfRpt.Core.FunctionalTests.Models;

public class PersonnelReadModel
{
    public required string DisplayName { get; set; }

    public UserStaus? Status { get; set; }

    public PersonnelRoles? Roles { get; set; }
}
