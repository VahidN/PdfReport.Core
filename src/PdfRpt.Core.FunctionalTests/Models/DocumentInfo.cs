using System.ComponentModel;

namespace PdfRpt.Core.FunctionalTests.Models;

public class DocumentInfo
{
    public int Id { get; set; }

    [DisplayName(displayName: "تاریخ")]
    public required string Date { get; set; }

    [DisplayName(displayName: "روز هفته")]
    public required string Day { get; set; }
}
