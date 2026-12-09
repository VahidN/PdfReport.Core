namespace PdfRpt.Core.Contracts;

/// <summary>
///     Hold's digital signature's info.
/// </summary>
public class Signature
{
    /// <summary>
    ///     Sets the CertificateFile's info.
    /// </summary>
    public required CertificateFile CertificateFile { get; set; }

    /// <summary>
    ///     Sets the signing reason.
    /// </summary>
    public required SigningInfo SigningInfo { get; set; }

    /// <summary>
    ///     VisibleSignature's info.
    ///     It can be null.
    /// </summary>
    public required VisibleSignature VisibleSignature { get; set; }
}
