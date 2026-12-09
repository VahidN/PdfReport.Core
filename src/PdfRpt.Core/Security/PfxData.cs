using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.X509;

namespace PdfRpt.Core.Security;

/// <summary>
///     A Personal Information Exchange File Info
/// </summary>
public class PfxData
{
    /// <summary>
    ///     Represents an X509 certificate
    /// </summary>
    public required X509Certificate[] X509PrivateKeys { get; set; }

    /// <summary>
    ///     Certificate's public key
    /// </summary>
    public required ICipherParameters PublicKey { get; set; }
}
