using System.Drawing;
using iTextSharp.text.pdf;
using Image = iTextSharp.text.Image;
using Rectangle = iTextSharp.text.Rectangle;

namespace PdfRpt.Core.Helper;

/// <summary>
///     Contains the definition of some useful vector images
/// </summary>
public static class VectorImages
{
    /// <summary>
    ///     A vector checkmark image's definition
    /// </summary>
    /// <param name="position">position of the drawing</param>
    /// <param name="contentByte">drawing canvas</param>
    /// <param name="color">fill color</param>
    /// <returns>a vector image</returns>
    public static Image DrawCheckmark(Rectangle position, PdfContentByte contentByte, Color color)
    {
        var img = CheckmarkImage(contentByte, color);
        img.DrawCheckmarkImageAtPosition(position);

        return img;
    }

    /// <summary>
    ///     Draws the images at the specified location.
    /// </summary>
    /// <param name="img">Image</param>
    /// <param name="position">position of the drawing</param>
    /// <param name="newWidth">ScaleAbsolute's newWidth</param>
    /// <param name="newHeight">ScaleAbsolute's newHeight</param>
    public static Image DrawCheckmarkImageAtPosition(this Image img, Rectangle position, float newWidth = 40,
        float newHeight = 40)
    {
        if (img is null)
        {
            throw new ArgumentNullException(nameof(img));
        }

        if (position is null)
        {
            throw new ArgumentNullException(nameof(position));
        }

        img.ScaleAbsolute(newWidth, newHeight);

        img.SetAbsolutePosition((position.Right + position.Left - (img.PlainWidth / 4)) / 2,
            ((position.Bottom + position.Top) / 2) - (img.PlainHeight / 4) - 2);

        return img;
    }

    /// <summary>
    ///     A vector checkmark image's definition
    /// </summary>
    /// <param name="contentByte">drawing canvas</param>
    /// <param name="color">fill color</param>
    /// <returns>a vector image</returns>
    public static Image CheckmarkImage(PdfContentByte contentByte, Color color)
    {
        if (contentByte is null)
        {
            throw new ArgumentNullException(nameof(contentByte));
        }

        var template = contentByte.CreateTemplate(width: 260, height: 260);

        template.MoveTo(x: 38.33889376f, y: 67.35513328f);

        template.CurveTo(x1: 39.90689547f, y1: 67.35509017f, x2: 41.09296342f,
            y2: 66.03921993f, x3: 41.89711165f, y3: 63.40748424f);

        template.CurveTo(x1: 43.50531445f, y1: 58.47289182f, x2: 44.65118131f,
            y2: 56.00562195f, x3: 45.33470755f, y3: 56.0056459f);

        template.CurveTo(x1: 45.85735449f, y1: 56.00562195f, x2: 46.40013944f,
            y2: 56.41682961f, x3: 46.96305772f, y3: 57.23928802f);

        template.CurveTo(x1: 58.2608517f, y1: 75.74384316f, x2: 68.7143666f,
            y2: 90.71198997f, x3: 78.32362116f, y3: 102.14379168f);

        template.CurveTo(x1: 80.81631349f, y1: 105.10443984f, x2: 84.77658911f,
            y2: 106.58480942f, x3: 90.20445269f, y3: 106.58489085f);

        template.CurveTo(x1: 91.49097185f, y1: 106.58480942f, x2: 92.35539361f,
            y2: 106.46145048f, x3: 92.79773204f, y3: 106.21480444f);

        template.CurveTo(x1: 93.23991593f, y1: 105.96799555f, x2: 93.4610547f,
            y2: 105.65958382f, x3: 93.46113432f, y3: 105.28956447f);

        template.CurveTo(x1: 93.4610547f, y1: 104.71379041f, x2: 92.7976618f,
            y2: 103.58294901f, x3: 91.47094155f, y3: 101.89705463f);

        template.CurveTo(x1: 75.95141033f, y1: 82.81670149f, x2: 61.55772504f,
            y2: 62.66726353f, x3: 48.28984822f, y3: 41.44869669f);

        template.CurveTo(x1: 47.36506862f, y1: 39.96831273f, x2: 45.47540199f,
            y2: 39.22812555f, x3: 42.62081088f, y3: 39.22813992f);

        template.CurveTo(x1: 39.72597184f, y1: 39.22812555f, x2: 38.0172148f,
            y2: 39.35149407f, x3: 37.49457722f, y3: 39.5982407f);

        template.CurveTo(x1: 36.12755286f, y1: 40.2150402f, x2: 34.51931728f,
            y2: 43.36081778f, x3: 32.66987047f, y3: 49.03557823f);

        template.CurveTo(x1: 30.57914689f, y1: 55.32711903f, x2: 29.53378743f,
            y2: 59.27475848f, x3: 29.53381085f, y3: 60.87852533f);

        template.CurveTo(x1: 29.53378743f, y1: 62.60558406f, x2: 30.94099884f,
            y2: 64.27099685f, x3: 33.75542165f, y3: 65.87476369f);

        template.CurveTo(x1: 35.48425582f, y1: 66.86164481f, x2: 37.01207517f,
            y2: 67.35509017f, x3: 38.33889376f, y3: 67.35513328f);

        template.SetRgbColorFill(color.R, color.G, color.B);
        template.Fill();

        return Image.GetInstance(template);
    }

    /// <summary>
    ///     A vector cross sign image's definition
    /// </summary>
    /// <param name="position">position of the drawing</param>
    /// <param name="cb">drawing canvas</param>
    /// <param name="color">fill color</param>
    /// <returns>a vector image</returns>
    public static Image DrawCross(Rectangle position, PdfContentByte cb, Color color)
    {
        var img = CrossImage(cb, color);
        img.DrawCrossImageAtPosition(position);

        return img;
    }

    /// <summary>
    ///     Draws the images at the specified location.
    /// </summary>
    /// <param name="img">Image</param>
    /// <param name="position">position of the drawing</param>
    /// <param name="newWidth">ScaleAbsolute's newWidth</param>
    /// <param name="newHeight">ScaleAbsolute's newHeight</param>
    public static Image DrawCrossImageAtPosition(this Image img, Rectangle position, float newWidth = 30,
        float newHeight = 30)
    {
        if (img is null)
        {
            throw new ArgumentNullException(nameof(img));
        }

        if (position is null)
        {
            throw new ArgumentNullException(nameof(position));
        }

        img.ScaleAbsolute(newWidth, newHeight);

        img.SetAbsolutePosition((position.Right + position.Left - (img.PlainWidth / 4)) / 2,
            ((position.Bottom + position.Top) / 2) - (img.PlainHeight / 4));

        return img;
    }

    /// <summary>
    ///     A vector cross sign image's definition
    /// </summary>
    /// <param name="cb">drawing canvas</param>
    /// <param name="color">fill color</param>
    /// <returns>a vector image</returns>
    public static Image CrossImage(PdfContentByte cb, Color color)
    {
        if (cb is null)
        {
            throw new ArgumentNullException(nameof(cb));
        }

        var template = cb.CreateTemplate(width: 240, height: 240);

        template.NewPath();
        template.MoveTo(x: 13.57143f, y: 76.42857262f);
        template.LineTo(x: 23.57143f, y: 86.42857262f);
        template.LineTo(x: 48.57143f, y: 61.42857262f);
        template.LineTo(x: 73.57143f, y: 86.42857262f);
        template.LineTo(x: 83.57143f, y: 76.42857262f);
        template.LineTo(x: 58.57143f, y: 51.42857262f);
        template.LineTo(x: 83.57143f, y: 26.42857262f);
        template.LineTo(x: 73.57143f, y: 16.42857262f);
        template.LineTo(x: 48.57143f, y: 41.42857262f);
        template.LineTo(x: 23.57143f, y: 16.42857262f);
        template.LineTo(x: 13.57143f, y: 26.42857262f);
        template.LineTo(x: 38.57143f, y: 51.42857262f);
        template.ClosePath();

        template.NewPath();
        template.MoveTo(x: 13.57143f, y: 76.42857262f);
        template.LineTo(x: 23.57143f, y: 86.42857262f);
        template.LineTo(x: 48.57143f, y: 61.42857262f);
        template.LineTo(x: 73.57143f, y: 86.42857262f);
        template.LineTo(x: 83.57143f, y: 76.42857262f);
        template.LineTo(x: 58.57143f, y: 51.42857262f);
        template.LineTo(x: 83.57143f, y: 26.42857262f);
        template.LineTo(x: 73.57143f, y: 16.42857262f);
        template.LineTo(x: 48.57143f, y: 41.42857262f);
        template.LineTo(x: 23.57143f, y: 16.42857262f);
        template.LineTo(x: 13.57143f, y: 26.42857262f);
        template.LineTo(x: 38.57143f, y: 51.42857262f);
        template.ClosePath();

        template.NewPath();
        template.MoveTo(x: 13.57143f, y: 76.42857262f);
        template.LineTo(x: 23.57143f, y: 86.42857262f);
        template.LineTo(x: 48.57143f, y: 61.42857262f);
        template.LineTo(x: 73.57143f, y: 86.42857262f);
        template.LineTo(x: 83.57143f, y: 76.42857262f);
        template.LineTo(x: 58.57143f, y: 51.42857262f);
        template.LineTo(x: 83.57143f, y: 26.42857262f);
        template.LineTo(x: 73.57143f, y: 16.42857262f);
        template.LineTo(x: 48.57143f, y: 41.42857262f);
        template.LineTo(x: 23.57143f, y: 16.42857262f);
        template.LineTo(x: 13.57143f, y: 26.42857262f);
        template.LineTo(x: 38.57143f, y: 51.42857262f);
        template.ClosePath();

        template.SetRgbColorFill(color.R, color.G, color.B);
        template.Fill();

        return Image.GetInstance(template);
    }
}
