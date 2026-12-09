namespace PdfRpt.Core.FunctionalTests.Models;

public class Expense
{
    public DateTime Date { get; set; }

    public required string Department { get; set; }

    public decimal Expenses { get; set; }
}
