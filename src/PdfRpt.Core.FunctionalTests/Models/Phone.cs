namespace PdfRpt.Core.FunctionalTests.Models;

public class Phone
{
    public Phone(PhoneType phoneType, string areaCode, string phoneNumber)
    {
        PhoneType = phoneType;
        AreaCode = areaCode;
        PhoneNumber = phoneNumber;
    }

    public PhoneType PhoneType { get; set; }

    public string AreaCode { get; set; }

    public string PhoneNumber { get; set; }
}
