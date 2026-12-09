namespace PdfRpt.Core.FunctionalTests.Models;

public class Transaction
{
    public Transaction() { }

    public Transaction(DateTime date, string salesPerson, string product,
        float salePrice)
    {
        Date = date;
        SalesPerson = salesPerson;
        Product = product;
        SalePrice = salePrice;
    }

    public int Id { get; set; }

    public DateTime Date { get; set; }

    public string? Description { get; set; }

    public float SalePrice { get; set; }

    public TransactionType Type { get; set; }

    public string? SalesPerson { get; set; }

    public string? Product { get; set; }
}
