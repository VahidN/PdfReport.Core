using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Security;

/// <summary>
///     Applies PDF Encryption Options
/// </summary>
public class EncryptionWorker
{
    /// <summary>
    ///     Sets the encryption options for this document.
    ///     Leave it as null if you don't want to use it.
    /// </summary>
    public DocumentSecurity? DocumentSecurity { get; set; }

    /// <summary>
    ///     Document object
    /// </summary>
    public required Document PdfDoc { get; set; }

    /// <summary>
    ///     PdfWriter Object
    /// </summary>
    public required PdfWriter PdfWriter { get; set; }

    // Public Methods (2)

    /// <summary>
    ///     Enable Encryption
    /// </summary>
    public void ApplyEncryption()
    {
        //encryption can only be added before opening the document
        if (DocumentSecurity is null)
        {
            return;
        }

        if (DocumentSecurity.EncryptionPreferences is null)
        {
            return;
        }

        var permissionsList = new List<int>();
        var permissions = 0;

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions is null)
        {
            throw new InvalidOperationException(message: "Please set the DocumentPermissions.");
        }

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions.AllowPrinting)
        {
            permissions |= PdfWriter.AllowPrinting;
            permissionsList.Add(PdfWriter.AllowPrinting);
        }

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions.AllowModifyContents)
        {
            permissions |= PdfWriter.AllowModifyContents;
            permissionsList.Add(PdfWriter.AllowModifyContents);
        }

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions.AllowCopy)
        {
            permissions |= PdfWriter.AllowCopy;
            permissionsList.Add(PdfWriter.AllowCopy);
        }

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions.AllowModifyAnnotations)
        {
            permissions |= PdfWriter.AllowModifyAnnotations;
            permissionsList.Add(PdfWriter.AllowModifyAnnotations);
        }

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions.AllowFillIn)
        {
            permissions |= PdfWriter.AllowFillIn;
            permissionsList.Add(PdfWriter.AllowFillIn);
        }

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions.AllowScreenReaders)
        {
            permissions |= PdfWriter.AllowScreenReaders;
            permissionsList.Add(PdfWriter.AllowScreenReaders);
        }

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions.AllowAssembly)
        {
            permissions |= PdfWriter.AllowAssembly;
            permissionsList.Add(PdfWriter.AllowAssembly);
        }

        if (DocumentSecurity.EncryptionPreferences.DocumentPermissions.AllowDegradedPrinting)
        {
            permissions |= PdfWriter.AllowDegradedPrinting;
            permissionsList.Add(PdfWriter.AllowDegradedPrinting);
        }

        setPasswordEncryption(permissions);
        setPublicKeyEncryption(permissionsList);
    }

    /// <summary>
    ///     Applies a digital signature to a document
    /// </summary>
    public void ApplySignature(Stream pdfStreamOutput)
    {
        if (pdfStreamOutput is null)
        {
            throw new ArgumentNullException(nameof(pdfStreamOutput));
        }

        if (DocumentSecurity is null)
        {
            return;
        }

        if (DocumentSecurity.DigitalSignature is null)
        {
            return;
        }

        if (DocumentSecurity.EncryptionPreferences is null)
        {
            return;
        }

        // close the document without closing the underlying stream
        PdfWriter.CloseStream = false;
        PdfDoc.Close();
        pdfStreamOutput.Position = 0;

        signPasswordEncryption(pdfStreamOutput);
        signPublicKeyEncryption(pdfStreamOutput);
    }

    // Private Methods (4)

    private void setPasswordEncryption(int permissions)
    {
        if (DocumentSecurity?.EncryptionPreferences?.EncryptionType != EncryptionType.PasswordEncryption)
        {
            return;
        }

        var encryptionEditPassword = DocumentSecurity?.EncryptionPreferences?.PasswordEncryption?.EditPassword;

        if (string.IsNullOrEmpty(encryptionEditPassword))
        {
            return;
        }

        byte[]? readPassword = null;

        var encryptionReadPassword = DocumentSecurity?.EncryptionPreferences?.PasswordEncryption?.ReadPassword;

        if (!string.IsNullOrEmpty(encryptionReadPassword))
        {
            readPassword = Encoding.UTF8.GetBytes(encryptionReadPassword);
        }

        var editPassword = Encoding.UTF8.GetBytes(encryptionEditPassword);

        PdfWriter.SetEncryption(readPassword, editPassword, permissions,
            PdfWriter.ENCRYPTION_AES_256_V3);
    }

    private void setPublicKeyEncryption(List<int> permissionsList)
    {
        if (DocumentSecurity?.EncryptionPreferences?.EncryptionType != EncryptionType.PublicKeyEncryption)
        {
            return;
        }

        if (permissionsList.Count == 0)
        {
            permissionsList.Add(PdfWriter.AllowScreenReaders);
        }

        var certs = PfxReader.ReadCertificate(
            DocumentSecurity?.EncryptionPreferences?.PublicKeyEncryption?.PfxPath ??
            throw new InvalidOperationException(message: "PfxPath is not set."),
            DocumentSecurity?.EncryptionPreferences?.PublicKeyEncryption?.PfxPassword ??
            throw new InvalidOperationException(message: "PfxPassword is not set."));

        PdfWriter.SetEncryption(certs.X509PrivateKeys, [.. permissionsList], PdfWriter.ENCRYPTION_AES_256_V3);
    }

    private void signPasswordEncryption(Stream pdfStreamOutput)
    {
        if (DocumentSecurity?.EncryptionPreferences?.EncryptionType != EncryptionType.PasswordEncryption)
        {
            return;
        }

        var encryptionEditPassword = DocumentSecurity.EncryptionPreferences.PasswordEncryption?.EditPassword;

        if (string.IsNullOrEmpty(encryptionEditPassword))
        {
            return;
        }

        var editPassword = Encoding.UTF8.GetBytes(encryptionEditPassword);

        DocumentSecurity.DigitalSignature?.CertificateFile.AppendSignature = true;

        new SignatureWriter
        {
            SignatureData = new Signature
            {
                CertificateFile =
                    DocumentSecurity.DigitalSignature?.CertificateFile ??
                    throw new InvalidOperationException(message: "CertificateFile is not set."),
                SigningInfo =
                    DocumentSecurity.DigitalSignature?.SigningInfo ??
                    throw new InvalidOperationException(message: "SigningInfo is not set."),
                VisibleSignature = DocumentSecurity.DigitalSignature?.VisibleSignature ??
                                   throw new InvalidOperationException(message: "VisibleSignature is not set.")
            }
        }.SignPdf(pdfStreamOutput, editPassword);
    }

    private void signPublicKeyEncryption(Stream pdfStreamOutput)
    {
        if (DocumentSecurity?.EncryptionPreferences?.EncryptionType != EncryptionType.PublicKeyEncryption)
        {
            return;
        }

        var pfxData = PfxReader.ReadCertificate(
            DocumentSecurity.EncryptionPreferences.PublicKeyEncryption?.PfxPath ??
            throw new InvalidOperationException(message: "PfxPath is not set."),
            DocumentSecurity.EncryptionPreferences.PublicKeyEncryption?.PfxPassword ??
            throw new InvalidOperationException(message: "PfxPassword is not set."));

        DocumentSecurity.DigitalSignature?.CertificateFile.AppendSignature = true;

        new SignatureWriter
        {
            SignatureData = new Signature
            {
                CertificateFile =
                    DocumentSecurity.DigitalSignature?.CertificateFile ??
                    throw new InvalidOperationException(message: "CertificateFile is not set."),
                SigningInfo =
                    DocumentSecurity.DigitalSignature?.SigningInfo ??
                    throw new InvalidOperationException(message: "SigningInfo is not set."),
                VisibleSignature = DocumentSecurity.DigitalSignature?.VisibleSignature ??
                                   throw new InvalidOperationException(message: "VisibleSignature is not set.")
            }
        }.SignPdf(pdfStreamOutput, pfxData);
    }
}
