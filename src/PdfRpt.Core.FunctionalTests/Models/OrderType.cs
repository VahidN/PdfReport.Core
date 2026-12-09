namespace PdfRpt.Core.FunctionalTests.Models;

public enum OrderType
{
    Ordinary,

    [System.ComponentModel.Description(description: "From Company A")]
    FromCompanyA,

    [System.ComponentModel.Description(description: "From Company B")]
    FromCompanyB
}
