namespace PdfRpt.Core.FunctionalTests.Models;

public class Orders
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public required Person Customer { get; set; }

    public IList<Order> OrdersList { get; set; } = [];
}
