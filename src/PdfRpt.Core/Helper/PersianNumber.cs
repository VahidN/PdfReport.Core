#if NET40
using PdfRpt.Core.Core.Helper;
#endif

namespace PdfRpt.Core.Helper;

/// <summary>
///     English numbers to Persian numbers converter and vice versa.
/// </summary>
public static class PersianNumber
{
    /// <summary>
    ///     Converts English digits of a given string to their equivalent Persian digits.
    /// </summary>
    /// <param name="number">English number</param>
    /// <returns></returns>
    public static string ToPersianNumbers(this int number)
        => number.ToString(CultureInfo.InvariantCulture).ToPersianNumbers();

    /// <summary>
    ///     Converts English digits of a given string to their equivalent Persian digits.
    /// </summary>
    /// <param name="number">English number</param>
    /// <returns></returns>
    public static string ToPersianNumbers(this long number)
        => number.ToString(CultureInfo.InvariantCulture).ToPersianNumbers();

    /// <summary>
    ///     Converts English digits of a given string to their equivalent Persian digits.
    /// </summary>
    /// <param name="number">English number</param>
    /// <returns></returns>
    public static string ToPersianNumbers(this int? number)
    {
        if (!number.HasValue)
        {
            number = 0;
        }

        return number.Value.ToString(CultureInfo.InvariantCulture).ToPersianNumbers();
    }

    /// <summary>
    ///     Converts English digits of a given string to their equivalent Persian digits.
    /// </summary>
    /// <param name="number">English number</param>
    /// <returns></returns>
    public static string ToPersianNumbers(this long? number)
    {
        if (!number.HasValue)
        {
            number = 0;
        }

        return number.Value.ToString(CultureInfo.InvariantCulture).ToPersianNumbers();
    }

    /// <summary>
    ///     Converts English digits of a given string to their equivalent Persian digits.
    /// </summary>
    /// <param name="data">English number</param>
    /// <returns></returns>
    public static string ToPersianNumbers(this string data)
    {
        if (string.IsNullOrEmpty(data))
        {
            return string.Empty;
        }

        return data.Replace(oldValue: "0", newValue: "۰", StringComparison.Ordinal)
            .Replace(oldValue: "1", newValue: "۱", StringComparison.Ordinal)
            .Replace(oldValue: "2", newValue: "۲", StringComparison.Ordinal)
            .Replace(oldValue: "3", newValue: "۳", StringComparison.Ordinal)
            .Replace(oldValue: "4", newValue: "۴", StringComparison.Ordinal)
            .Replace(oldValue: "5", newValue: "۵", StringComparison.Ordinal)
            .Replace(oldValue: "6", newValue: "۶", StringComparison.Ordinal)
            .Replace(oldValue: "7", newValue: "۷", StringComparison.Ordinal)
            .Replace(oldValue: "8", newValue: "۸", StringComparison.Ordinal)
            .Replace(oldValue: "9", newValue: "۹", StringComparison.Ordinal)
            .Replace(oldValue: ".", newValue: ",", StringComparison.Ordinal);
    }

    /// <summary>
    ///     Converts Persian digits of a given string to their equivalent English digits.
    /// </summary>
    /// <param name="data">Persian number</param>
    /// <returns></returns>
    public static string ToEnglishNumbers(this string data)
    {
        if (string.IsNullOrEmpty(data))
        {
            return string.Empty;
        }

        return data.Replace(oldValue: "۰", newValue: "0", StringComparison.Ordinal)
            .Replace(oldValue: "۱", newValue: "1", StringComparison.Ordinal)
            .Replace(oldValue: "۲", newValue: "2", StringComparison.Ordinal)
            .Replace(oldValue: "۳", newValue: "3", StringComparison.Ordinal)
            .Replace(oldValue: "۴", newValue: "4", StringComparison.Ordinal)
            .Replace(oldValue: "۵", newValue: "5", StringComparison.Ordinal)
            .Replace(oldValue: "۶", newValue: "6", StringComparison.Ordinal)
            .Replace(oldValue: "۷", newValue: "7", StringComparison.Ordinal)
            .Replace(oldValue: "۸", newValue: "8", StringComparison.Ordinal)
            .Replace(oldValue: "۹", newValue: "9", StringComparison.Ordinal);
    }
}
