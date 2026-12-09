namespace PdfRpt.Core.FunctionalTests.Models;

public class Order
{
    public int Id { get; set; }

    public int Price { get; set; }

    public required string Description { get; set; }

    public OrderType Type { get; set; }
}
