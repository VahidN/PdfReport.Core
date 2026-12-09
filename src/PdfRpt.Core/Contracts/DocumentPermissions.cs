namespace PdfRpt.Core.Contracts;

/// <summary>
///     Document Permissions
/// </summary>
public class DocumentPermissions
{
    /// <summary>
    ///     This setting will be ignored, if no EncryptionType is used or at least EditPassword is not set (ReadPassword can be
    ///     null).
    /// </summary>
    public bool AllowPrinting { get; set; }

    /// <summary>
    ///     This setting will be ignored, if no EncryptionType is used or at least EditPassword is not set (ReadPassword can be
    ///     null).
    /// </summary>
    public bool AllowModifyContents { get; set; }

    /// <summary>
    ///     This setting will be ignored, if no EncryptionType is used or at least EditPassword is not set (ReadPassword can be
    ///     null).
    /// </summary>
    public bool AllowCopy { get; set; }

    /// <summary>
    ///     This setting will be ignored, if no EncryptionType is used or at least EditPassword is not set (ReadPassword can be
    ///     null).
    /// </summary>
    public bool AllowModifyAnnotations { get; set; }

    /// <summary>
    ///     This setting will be ignored, if no EncryptionType is used or at least EditPassword is not set (ReadPassword can be
    ///     null).
    /// </summary>
    public bool AllowFillIn { get; set; }

    /// <summary>
    ///     This setting will be ignored, if no EncryptionType is used or at least EditPassword is not set (ReadPassword can be
    ///     null).
    /// </summary>
    public bool AllowScreenReaders { get; set; }

    /// <summary>
    ///     This setting will be ignored, if no EncryptionType is used or at least EditPassword is not set (ReadPassword can be
    ///     null).
    /// </summary>
    public bool AllowAssembly { get; set; }

    /// <summary>
    ///     This setting will be ignored, if no EncryptionType is used or at least EditPassword is not set (ReadPassword can be
    ///     null).
    /// </summary>
    public bool AllowDegradedPrinting { get; set; }
}
