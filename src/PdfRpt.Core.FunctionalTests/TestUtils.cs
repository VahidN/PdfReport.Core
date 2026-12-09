using System.Runtime.CompilerServices;
using iTextSharp.text;
using iTextSharp.text.exceptions;
using iTextSharp.text.pdf;

namespace PdfRpt.Core.FunctionalTests;

public static class TestUtils
{
    public static string GetBaseDir()
    {
        var currentAssembly = typeof(TestUtils).GetTypeInfo().Assembly;

        var root = Path.GetDirectoryName(currentAssembly.Location) ??
                   throw new InvalidOperationException(message: "root is not set.");

        var idx = root.IndexOf($"{Path.DirectorySeparatorChar}bin", StringComparison.OrdinalIgnoreCase);

        return root.Substring(startIndex: 0, idx);
    }

    public static string GetImagePath(string fileName) => Path.Combine(GetBaseDir(), path2: "Images", fileName);

    public static string GetDataFilePath(string fileName) => Path.Combine(GetBaseDir(), path2: "Data", fileName);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string GetOutputFileName([CallerMemberName] string? methodName = null)
        => Path.Combine(GetOutputFolder(), $"{methodName}.pdf");

    public static string GetOutputFolder()
    {
        var dir = Path.Combine(GetBaseDir(), path2: "bin", path3: "out");

        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        return dir;
    }

    public static string GetWingdingFontPath() => Path.Combine(GetBaseDir(), path2: "fonts", path3: "wingding.ttf");

    public static string GetTahomaFontPath() => Path.Combine(GetBaseDir(), path2: "fonts", path3: "tahoma.ttf");

    public static string GetVerdanaFontPath() => Path.Combine(GetBaseDir(), path2: "fonts", path3: "verdana.ttf");

    public static Font GetUnicodeFont(string fontName, string fontFilePath, float size,
        int style, BaseColor color)
    {
        if (!FontFactory.IsRegistered(fontName))
        {
            FontFactory.Register(fontFilePath);
        }

        return FontFactory.GetFont(fontName, BaseFont.IDENTITY_H, BaseFont.EMBEDDED,
            size, style, color);
    }

    public static void VerifyPdfFileIsReadable(byte[] file)
    {
        using var reader = new PdfReader(file);

        var author = reader.Info[key: "Author"];

        if (string.IsNullOrWhiteSpace(author) || !author.Equals(value: "Vahid", StringComparison.Ordinal))
        {
            throw new InvalidPdfException(message: "This is not a valid PDF file.");
        }
    }

    public static void VerifyPdfFileIsReadable(string filePath)
    {
        if (filePath is null)
        {
            throw new ArgumentNullException(nameof(filePath));
        }

        VerifyPdfFileIsReadable(File.ReadAllBytes(filePath));
    }
}
