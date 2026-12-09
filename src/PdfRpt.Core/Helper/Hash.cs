using System.Text;

namespace PdfRpt.Core.Helper;

/// <summary>
///     Hash class contains some useful hashing methods such as MD5.
/// </summary>
public static class Hash
{
    /// <summary>
    ///     Calculates the MD5 of a byte array.
    /// </summary>
    public static string SHA256Hash(this byte[] inputBytes)
    {
        // step 1, calculate MD5 hash from input
        using var md5 = SHA256.Create();
        var hash = md5.ComputeHash(inputBytes);

        // step 2, convert byte array to hex string
        var sb = new StringBuilder();

        for (var i = 0; i < hash.Length; i++)
        {
            sb.Append(hash[i].ToString(format: "X2", CultureInfo.InvariantCulture));
        }

        return sb.ToString();
    }

    /// <summary>
    ///     Calculates the MD5 of the input string.
    /// </summary>
    public static string SHA256Hash(this string strPass)
    {
        var data = Encoding.UTF8.GetBytes(strPass);

        return data.SHA256Hash();
    }
}
