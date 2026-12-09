namespace PdfRpt.Core.Helper;

/// <summary>
///     ExcelHelper class.
/// </summary>
public static class ExcelHelper
{
    //The correct method to convert width to pixel is:
    //Pixel =Truncate(((256 * {width} + Truncate(128/{Maximum DigitWidth}))/256)*{Maximum Digit Width})

    //The correct method to convert pixel to width is:
    //1. use the formula =Truncate(({pixels}-5)/{Maximum Digit Width} * 100+0.5)/100 
    //    to convert pixel to character number.
    //2. use the formula width = Truncate([{Number of Characters} * {Maximum Digit Width} + {5 pixel padding}]/{Maximum Digit Width}*256)/256 
    //    to convert the character number to width.

    /// <summary>
    ///     MTU PER PIXEL
    /// </summary>
    public const int MtuPerPixel = 9525;

    /// <summary>
    ///     convert height to pixel
    /// </summary>
    /// <param name="excelRowHeight">RowHeight</param>
    /// <returns></returns>
    public static int RowHeight2Pixel(this double excelRowHeight)
    {
        var pixels = decimal.Truncate((decimal)(excelRowHeight / 0.75));

        return Convert.ToInt32(pixels, CultureInfo.InvariantCulture);
    }

    /// <summary>
    ///     convert height to pixel
    /// </summary>
    /// <param name="pixels">pixels</param>
    /// <returns></returns>
    public static double Pixel2RowHeight(this int pixels) => pixels * 0.75;

    /// <summary>
    ///     convert MTU to pixel
    /// </summary>
    /// <param name="mtus">mtus</param>
    /// <returns></returns>
    public static int Mtu2Pixel(this int mtus)
    {
        var pixels = decimal.Truncate((decimal)mtus / MtuPerPixel);

        return Convert.ToInt32(pixels, CultureInfo.InvariantCulture);
    }

    /// <summary>
    ///     convert pixel to MTU
    /// </summary>
    /// <param name="pixels">pixels</param>
    /// <returns></returns>
    public static int Pixel2Mtu(this int pixels) => pixels * MtuPerPixel;
}
