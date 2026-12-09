namespace PdfRpt.Core.Contracts;

/// <summary>
///     Holds the signing related info
/// </summary>
public class SigningInfo
{
    /// <summary>
    ///     Sets the signing reason
    /// </summary>
    public required string Reason { get; set; }

    /// <summary>
    ///     Sets the signing contract
    /// </summary>
    public required string Contact { get; set; }

    /// <summary>
    ///     Sets the signing location
    /// </summary>
    public required string Location { get; set; }
}
