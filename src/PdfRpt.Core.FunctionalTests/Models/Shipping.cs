namespace PdfRpt.Core.FunctionalTests.Models;

public class Shipping
{
    public required string Type { get; set; }

    public int Number { get; set; }

    public int OrderNumber { get; set; }

    public required string Name { get; set; }

    public int Quantity { get; set; }

    public float Weight { get; set; }

    public required string Destination { get; set; }

    public DateTime ClearanceDate { get; set; }

    public required string Description { get; set; }
}
