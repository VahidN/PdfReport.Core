using iTextSharp.text;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.X509;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.Security;

/// <summary>
///     Applies a digital signature to a document
/// </summary>
public class SignatureWriter
{
    private ICipherParameters? _asymmetricKeyParameter;
    private X509Certificate[]? _chain;

    /// <summary>
    ///     Digital signature's info
    /// </summary>
    public required Signature SignatureData { get; set; }

    // Public Methods (6)

    /// <summary>
    ///     Applies a digital signature to a document
    /// </summary>
    /// <param name="inputPdfStream">Input/Output pdf file's stream</param>
    /// <param name="ownerPassword">the password to read the document</param>
    public void SignPdf(Stream inputPdfStream, byte[] ownerPassword)
    {
        validateInputs();
        readCertificate();
        addSignature(inputPdfStream, ownerPassword);
    }

    /// <summary>
    ///     Applies a digital signature to a document
    /// </summary>
    /// <param name="inputPdfStream">Input/Output pdf file's stream</param>
    /// <param name="pfxData">The Personal Information Exchange File Info which is used to encrypt the file.</param>
    public void SignPdf(Stream inputPdfStream, PfxData pfxData)
    {
        if (inputPdfStream is null)
        {
            throw new ArgumentNullException(nameof(inputPdfStream));
        }

        if (pfxData is null)
        {
            throw new ArgumentNullException(nameof(pfxData));
        }

        validateInputs();
        readCertificate();
        addSignature(inputPdfStream, pfxData);
    }

    /// <summary>
    ///     Applies a digital signature to a document
    /// </summary>
    /// <param name="inputPdfPath">Input pdf file's path</param>
    /// <param name="outputPdfPath">Output/Signed pdf file's path</param>
    /// <param name="ownerPassword">the password to read the document</param>
    public void SignPdf(string inputPdfPath, string outputPdfPath, byte[] ownerPassword)
    {
        validateInputs();
        readCertificate();
        addSignature(inputPdfPath, outputPdfPath, ownerPassword);
    }

    /// <summary>
    ///     Applies a digital signature to a document
    /// </summary>
    /// <param name="inputPdfStream">Input pdf file's stream</param>
    /// <param name="outputPdfStream">Output/Signed pdf file's stream</param>
    /// <param name="ownerPassword">the password to read the document</param>
    public void SignPdf(Stream inputPdfStream, Stream outputPdfStream, byte[] ownerPassword)
    {
        validateInputs();
        readCertificate();
        addSignature(inputPdfStream, outputPdfStream, ownerPassword);
    }

    /// <summary>
    ///     Applies a digital signature to a document
    /// </summary>
    /// <param name="inputPdfPath">Input pdf file's path</param>
    /// <param name="outputPdfPath">Output/Signed pdf file's path</param>
    /// <param name="pfxData">The Personal Information Exchange File Info which is used to encrypt the file.</param>
    public void SignPdf(string inputPdfPath, string outputPdfPath, PfxData pfxData)
    {
        if (inputPdfPath is null)
        {
            throw new ArgumentNullException(nameof(inputPdfPath));
        }

        if (outputPdfPath is null)
        {
            throw new ArgumentNullException(nameof(outputPdfPath));
        }

        if (pfxData is null)
        {
            throw new ArgumentNullException(nameof(pfxData));
        }

        validateInputs();
        readCertificate();
        addSignature(inputPdfPath, outputPdfPath, pfxData);
    }

    /// <summary>
    ///     Applies a digital signature to a document
    /// </summary>
    /// <param name="inputPdfStream">Input pdf file's stream</param>
    /// <param name="outputPdfStream">Output/Signed pdf file's stream</param>
    /// <param name="pfxData">The Personal Information Exchange File Info which is used to encrypt the file.</param>
    public void SignPdf(Stream inputPdfStream, Stream outputPdfStream, PfxData pfxData)
    {
        if (inputPdfStream is null)
        {
            throw new ArgumentNullException(nameof(inputPdfStream));
        }

        if (outputPdfStream is null)
        {
            throw new ArgumentNullException(nameof(outputPdfStream));
        }

        if (pfxData is null)
        {
            throw new ArgumentNullException(nameof(pfxData));
        }

        validateInputs();
        readCertificate();
        addSignature(inputPdfStream, outputPdfStream, pfxData);
    }

    // Private Methods (16)

    private void addSignature(Stream inputPdfStream, byte[] ownerPassword)
    {
        byte[] buffer;

        using (var outputPdfStream = new MemoryStream())
        {
            using var pdfReader = new PdfReader(inputPdfStream, ownerPassword);

            using var stamper = PdfStamper.CreateSignature(pdfReader, outputPdfStream, pdfVersion: '\0',
                tempFile: null, SignatureData.CertificateFile.AppendSignature);

            tryAddSignature(stamper);
            stamper.Close();
            buffer = outputPdfStream.ToArray();
        }

        using (inputPdfStream = inputPdfStream.ReopenForWriting())
        using (var signedStream = new MemoryStream(buffer))
        {
            signedStream.WriteTo(inputPdfStream);
        }
    }

    private void addSignature(Stream inputPdfStream, PfxData pfxData)
    {
        byte[] buffer;

        using (var outputPdfStream = new MemoryStream())
        {
            using var pdfReader = new PdfReader(inputPdfStream, pfxData.X509PrivateKeys[0], pfxData.PublicKey);

            using var stamper = PdfStamper.CreateSignature(pdfReader, outputPdfStream, pdfVersion: '\0',
                tempFile: null, SignatureData.CertificateFile.AppendSignature);

            tryAddSignature(stamper);
            stamper.Close();
            buffer = outputPdfStream.ToArray();
        }

        inputPdfStream.Position = 0;
        inputPdfStream.SetLength(value: 0);

        using (var signedStream = new MemoryStream(buffer))
        {
            signedStream.WriteTo(inputPdfStream);
        }
    }

    private void addSignature(Stream inputPdfStream, Stream outputPdfStream, byte[] ownerPassword)
    {
        using var pdfReader = new PdfReader(inputPdfStream, ownerPassword);

        using var stamper = PdfStamper.CreateSignature(pdfReader, outputPdfStream, pdfVersion: '\0',
            tempFile: null, SignatureData.CertificateFile.AppendSignature);

        tryAddSignature(stamper);
        stamper.Close();
    }

    private void addSignature(string inputPdfPath, string outputPdfPath, byte[] ownerPassword)
    {
        if (string.IsNullOrEmpty(inputPdfPath) || !File.Exists(inputPdfPath))
        {
            throw new FileNotFoundException(message: "Please specify a valid InputPdfPath");
        }

        if (string.IsNullOrEmpty(outputPdfPath) || !File.Exists(outputPdfPath))
        {
            throw new FileNotFoundException(message: "Please specify a valid OutputPdfPath");
        }

        using var stream = new FileStream(outputPdfPath, FileMode.Create, FileAccess.Write);

        using var pdfReader = new PdfReader(inputPdfPath, ownerPassword);

        using var stamper = PdfStamper.CreateSignature(pdfReader, stream, pdfVersion: '\0',
            tempFile: null, SignatureData.CertificateFile.AppendSignature);

        tryAddSignature(stamper);
        stamper.Close();
    }

    private void addSignature(Stream inputPdfStream, Stream outputPdfStream, PfxData pfxData)
    {
        using var pdfReader = new PdfReader(inputPdfStream, pfxData.X509PrivateKeys[0], pfxData.PublicKey);

        using var stamper = PdfStamper.CreateSignature(pdfReader, outputPdfStream, pdfVersion: '\0',
            tempFile: null, SignatureData.CertificateFile.AppendSignature);

        tryAddSignature(stamper);
        stamper.Close();
    }

    private void addSignature(string inputPdfPath, string outputPdfPath, PfxData pfxData)
    {
        if (string.IsNullOrEmpty(inputPdfPath) || !File.Exists(inputPdfPath))
        {
            throw new FileNotFoundException(message: "Please specify a valid InputPdfPath");
        }

        if (string.IsNullOrEmpty(outputPdfPath) || !File.Exists(outputPdfPath))
        {
            throw new FileNotFoundException(message: "Please specify a valid OutputPdfPath");
        }

        using var stream = new FileStream(outputPdfPath, FileMode.Create, FileAccess.Write);
        using var pdfReader = new PdfReader(inputPdfPath, pfxData.X509PrivateKeys[0], pfxData.PublicKey);

        using var stamper = PdfStamper.CreateSignature(pdfReader, stream, pdfVersion: '\0',
            tempFile: null, SignatureData.CertificateFile.AppendSignature);

        tryAddSignature(stamper);
        stamper.Close();
    }

    private void addVisibleSignature(PdfSignatureAppearance signAppearance, PdfStamper stamper)
    {
        if (SignatureData.VisibleSignature is null)
        {
            return;
        }

        signAppearance.Image = string.IsNullOrEmpty(SignatureData.VisibleSignature.ImagePath)
            ? null
            : Image.GetInstance(SignatureData.VisibleSignature.ImagePath);

        signAppearance.Layer2Text = SignatureData.VisibleSignature.CustomText;

        if (SignatureData.VisibleSignature.RunDirection is null)
        {
            SignatureData.VisibleSignature.RunDirection = PdfRunDirection.LeftToRight;
        }

        signAppearance.RunDirection = (int)SignatureData.VisibleSignature.RunDirection;
        signAppearance.Layer2Font = SignatureData.VisibleSignature.Font.Fonts[index: 0];

        var pageNumber = SignatureData.VisibleSignature.UseLastPageToShowSignature
            ? stamper.Reader.NumberOfPages
            : SignatureData.VisibleSignature.PageNumberToShowSignature;

        signAppearance.SetVisibleSignature(SignatureData.VisibleSignature.Position, pageNumber, fieldName: null);
    }

    private void readCertificate()
    {
        var certs = PfxReader.ReadCertificate(SignatureData.CertificateFile.PfxPath,
            SignatureData.CertificateFile.PfxPassword);

        _asymmetricKeyParameter = certs.PublicKey;
        _chain = certs.X509PrivateKeys;
    }

    private void signWithoutTimeStampAuthority(PdfStamper stamper)
    {
        var signAppearance = stamper.SignatureAppearance;
        signAppearance.Reason = SignatureData.SigningInfo.Reason;
        signAppearance.Contact = SignatureData.SigningInfo.Contact;
        signAppearance.Location = SignatureData.SigningInfo.Location;
        addVisibleSignature(signAppearance, stamper);
        signDetached(signAppearance);
    }

    private void signDetached(PdfSignatureAppearance sap)
    {
        sap.CertificationLevel = PdfSignatureAppearance.CERTIFIED_NO_CHANGES_ALLOWED;

        sap.SetCrypto(_asymmetricKeyParameter, _chain, crlList: null,
            PdfSignatureAppearance.SelfSigned);
    }

    private void tryAddSignature(PdfStamper stamper) => signWithoutTimeStampAuthority(stamper);

    private void validateInputs()
    {
        if (SignatureData.CertificateFile is null)
        {
            throw new InvalidOperationException(message: "Please specify the CertificateFile");
        }

        if (string.IsNullOrEmpty(SignatureData.CertificateFile.PfxPassword))
        {
            throw new InvalidOperationException(message: "Please specify the PfxPassword");
        }

        if (string.IsNullOrEmpty(SignatureData.CertificateFile.PfxPath) ||
            !File.Exists(SignatureData.CertificateFile.PfxPath))
        {
            throw new FileNotFoundException(message: "Please specify a valid PfxPath");
        }

        if (SignatureData.SigningInfo is null)
        {
            throw new InvalidOperationException(message: "Please specify the SigningInfo");
        }

        if (string.IsNullOrEmpty(SignatureData.SigningInfo.Reason))
        {
            throw new InvalidOperationException(message: "Please specify the SigningReason");
        }

        if (string.IsNullOrEmpty(SignatureData.SigningInfo.Contact))
        {
            throw new InvalidOperationException(message: "Please specify the SigningContact");
        }

        if (string.IsNullOrEmpty(SignatureData.SigningInfo.Location))
        {
            throw new InvalidOperationException(message: "Please specify the SigningLocation");
        }
    }
}
