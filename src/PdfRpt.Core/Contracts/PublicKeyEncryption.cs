namespace PdfRpt.Core.Contracts;

/// <summary>
///     Using a personal information exchange file to encrypt the pdf file.
/// </summary>
public class PublicKeyEncryption
{
    /// <summary>
    ///     Certificate file's password
    /// </summary>
    public required string PfxPassword { get; set; }

    /// <summary>
    ///     Certificate file's path
    /// </summary>
    public required string PfxPath { get; set; }
}
