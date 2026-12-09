namespace PdfRpt.Core.FunctionalTests.Models;

[Flags]
public enum PersonnelRoles
{
    [System.ComponentModel.Description(description: "هيچكدام")]
    None = 0,

    [System.ComponentModel.Description(description: "نگهبان")]
    Guard = 1 << 0,

    [System.ComponentModel.Description(description: "راننده")]
    Driver = 1 << 1,

    [System.ComponentModel.Description(description: "كارمند")]
    Employee = 1 << 3
}
