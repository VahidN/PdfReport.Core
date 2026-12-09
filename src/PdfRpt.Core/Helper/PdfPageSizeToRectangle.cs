using iTextSharp.text;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.Helper;

/// <summary>
///     This class converts the most common paper sizes to their iTextSharp.text.Rectangle equivalents.
/// </summary>
public static class PdfPageSizeToRectangle
{
    /// <summary>
    ///     Converts the most common paper sizes to their iTextSharp.text.Rectangle equivalents.
    /// </summary>
    /// <param name="pageSize">page size</param>
    /// <returns>Rectangle</returns>
    public static Rectangle ToRectangle(this PdfPageSize pageSize)
        => pageSize switch
        {
            PdfPageSize.Letter => PageSize.Letter,
            PdfPageSize.Note => PageSize.Note,
            PdfPageSize.Legal => PageSize.Legal,
            PdfPageSize.Tabloid => PageSize.Tabloid,
            PdfPageSize.Executive => PageSize.Executive,
            PdfPageSize.Postcard => PageSize.Postcard,
            PdfPageSize.A0 => PageSize.A0,
            PdfPageSize.A1 => PageSize.A1,
            PdfPageSize.A2 => PageSize.A2,
            PdfPageSize.A3 => PageSize.A3,
            PdfPageSize.A4 => PageSize.A4,
            PdfPageSize.A5 => PageSize.A5,
            PdfPageSize.A6 => PageSize.A6,
            PdfPageSize.A7 => PageSize.A7,
            PdfPageSize.A8 => PageSize.A8,
            PdfPageSize.A9 => PageSize.A9,
            PdfPageSize.A10 => PageSize.A10,
            PdfPageSize.B0 => PageSize.B0,
            PdfPageSize.B1 => PageSize.B1,
            PdfPageSize.B2 => PageSize.B2,
            PdfPageSize.B3 => PageSize.B3,
            PdfPageSize.B4 => PageSize.B4,
            PdfPageSize.B5 => PageSize.B5,
            PdfPageSize.B6 => PageSize.B6,
            PdfPageSize.B7 => PageSize.B7,
            PdfPageSize.B8 => PageSize.B8,
            PdfPageSize.B9 => PageSize.B9,
            PdfPageSize.B10 => PageSize.B10,
            PdfPageSize.ArchE => PageSize.ArchE,
            PdfPageSize.ArchD => PageSize.ArchD,
            PdfPageSize.ArchC => PageSize.ArchC,
            PdfPageSize.ArchB => PageSize.ArchB,
            PdfPageSize.ArchA => PageSize.ArchA,
            PdfPageSize.AmericanFoolscap => PageSize.Flsa,
            PdfPageSize.EuropeanFoolscap => PageSize.Flse,
            PdfPageSize.HalfLetter => PageSize.Halfletter,
            PdfPageSize.Size11X17 => PageSize._11X17,
            PdfPageSize.ID1 => PageSize.Id1,
            PdfPageSize.ID2 => PageSize.Id2,
            PdfPageSize.ID3 => PageSize.Id3,
            PdfPageSize.Ledger => PageSize.Ledger,
            PdfPageSize.CrownQuarto => PageSize.CrownQuarto,
            PdfPageSize.LargeCrownQuarto => PageSize.LargeCrownQuarto,
            PdfPageSize.DemyQuarto => PageSize.DemyQuarto,
            PdfPageSize.RoyalQuarto => PageSize.RoyalQuarto,
            PdfPageSize.CrownOctavo => PageSize.CrownOctavo,
            PdfPageSize.LargeCrownOctavo => PageSize.LargeCrownOctavo,
            PdfPageSize.DemyOctavo => PageSize.DemyOctavo,
            PdfPageSize.RoyalOctavo => PageSize.RoyalOctavo,
            PdfPageSize.SmallPaperback => PageSize.SmallPaperback,
            PdfPageSize.PengiunSmallPaperback => PageSize.PenguinSmallPaperback,
            PdfPageSize.PenguinLargePaparback => PageSize.PenguinLargePaperback,
            _ => throw new InvalidOperationException(
                $"{pageSize} is undefined. please use the CustomPageSize to specify it.")
        };
}
