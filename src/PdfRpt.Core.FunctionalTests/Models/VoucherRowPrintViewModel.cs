namespace PdfRpt.Core.FunctionalTests.Models;

public class VoucherRowPrintViewModel
{
    public required string Title { get; set; }

    public int VoucherNumber { get; set; }

    public DateTime VoucherDate { get; set; }

    public required string Description { get; set; }

    public int Debtor { get; set; }

    public int Creditor { get; set; }

    public string CalculatedDetection => Debtor > 0 ? "بد" : "بس";

    public int CalculatedRemains => Debtor - Creditor;
}
