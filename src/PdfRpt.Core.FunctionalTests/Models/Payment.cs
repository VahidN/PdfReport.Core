namespace PdfRpt.Core.FunctionalTests.Models;

public class Payment
{
    public int Id { get; set; }

    public long UnitPrice { get; set; }

    public long Credit { get; set; }

    public long Debit { get; set; }
}
