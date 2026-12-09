using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Encryption Preferences Class.
/// </summary>
public class EncryptedFileBuilder
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public EncryptedFileBuilder() => EncryptionPreferences = new Encryption();

    /// <summary>
    ///     Gets the encryption options for this document.
    /// </summary>
    internal Encryption EncryptionPreferences { get; }

    /// <summary>
    ///     Using the AES algorithm to encrypt the pdf file.
    /// </summary>
    /// <param name="editPassword">The owner password. It can't be null, otherwise these settings will be ignored.</param>
    /// <param name="readPassword">The user password. It can be null.</param>
    public void WithPassword(string editPassword, string readPassword = "")
    {
        EncryptionPreferences.EncryptionType = EncryptionType.PasswordEncryption;

        EncryptionPreferences.PasswordEncryption = new PasswordEncryption
        {
            ReadPassword = readPassword,
            EditPassword = editPassword
        };
    }

    /// <summary>
    ///     Document Permissions.
    /// </summary>
    /// <param name="documentPermissions">Document Permissions.</param>
    public void WithPermissions(DocumentPermissions documentPermissions)
        => EncryptionPreferences.DocumentPermissions = documentPermissions;

    /// <summary>
    ///     Using a personal information exchange file to encrypt the pdf file.
    /// </summary>
    /// <param name="pfxPassword">Certificate file's password</param>
    /// <param name="pfxPath">Certificate file's path</param>
    public void WithPublicKey(string pfxPassword, string pfxPath)
    {
        EncryptionPreferences.EncryptionType = EncryptionType.PublicKeyEncryption;

        EncryptionPreferences.PublicKeyEncryption = new PublicKeyEncryption
        {
            PfxPassword = pfxPassword,
            PfxPath = pfxPath
        };
    }
}
