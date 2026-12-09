using System.Drawing;
using iTextSharp.text;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core;

/// <summary>
///     A set of a predefined main table's templates.
/// </summary>
public class BasicTemplateProvider : ITableTemplate
{
    private readonly Dictionary<BasicTemplate, BaseColor?> _alternatingRowBackgroundColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.NullTemplate, null
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.FromName(name: "PaleGoldenrod").ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.WhiteSmoke.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#CCCCCC").ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#CCCCCC").ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#DEBA84").ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(Color.White.ToArgb())
        }
    };

    private readonly Dictionary<BasicTemplate, BaseColor?> _alternatingRowFontColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.NullTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#003399").ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#284775").ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#4A3C8C").ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#000066").ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#330099").ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#8C4510").ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb())
        }
    };

    private readonly BasicTemplate _basicTemplate;

    private readonly Dictionary<BasicTemplate, BaseColor?> _cellBorderColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#336666").ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#DEDFDE").ToArgb())
        },
        {
            BasicTemplate.NullTemplate, null
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(Color.LightGray.ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(Color.LightGray.ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#999999").ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.FromName(name: "Tan").ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.LightGray.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(Color.LightGray.ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#E7E7FF").ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#CCCCCC").ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#CCCCCC").ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(Color.LightGray.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#999999").ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#999999").ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(Color.LightGray.ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(Color.LightGray.ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(Color.LightGray.ToArgb())
        }
    };

    private readonly Dictionary<BasicTemplate, IList<BaseColor?>?> _headerBackgroundColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#336666").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#246d6d").ToArgb())
            }
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#4A3C8C").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#56489c").ToArgb())
            }
        },
        {
            BasicTemplate.MochaTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#6B696B").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#5b5a5b").ToArgb())
            }
        },
        {
            BasicTemplate.NullTemplate, new List<BaseColor?>
            {
                null
            }
        },
        {
            BasicTemplate.OceanicaTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#003399").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#06399f").ToArgb())
            }
        },
        {
            BasicTemplate.ProfessionalTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#5D7B9D").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#4d7199").ToArgb())
            }
        },
        {
            BasicTemplate.RainyDayTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#000084").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#020291").ToArgb())
            }
        },
        {
            BasicTemplate.SandAndSkyTemplate, new List<BaseColor?>
            {
                new(Color.FromName(name: "Tan").ToArgb())
            }
        },
        {
            BasicTemplate.SilverTemplate, new List<BaseColor?>
            {
                new(Color.LightGray.ToArgb()),
                new(Color.DarkGray.ToArgb())
            }
        },
        {
            BasicTemplate.SimpleTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#1C5E55").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#16574e").ToArgb())
            }
        },
        {
            BasicTemplate.SlateTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#4A3C8C").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#3e317e").ToArgb())
            }
        },
        {
            BasicTemplate.SnowyPineTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#006699").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#025c89").ToArgb())
            }
        },
        {
            BasicTemplate.AppleOrchardTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#454545").ToArgb())
            }
        },
        {
            BasicTemplate.AutumnTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#990000").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#e80000").ToArgb())
            }
        },
        {
            BasicTemplate.BlackAndBlue1Template, new List<BaseColor?>
            {
                new(Color.Black.ToArgb())
            }
        },
        {
            BasicTemplate.BlackAndBlue2Template, new List<BaseColor?>
            {
                new(Color.Black.ToArgb())
            }
        },
        {
            BasicTemplate.BrownSugarTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#A55129").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b05327").ToArgb())
            }
        },
        {
            BasicTemplate.ClassicTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#507CD1").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#2f5fba").ToArgb())
            }
        },
        {
            BasicTemplate.ColorfulTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#990000").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#e80000").ToArgb())
            }
        }
    };

    private readonly Dictionary<BasicTemplate, BaseColor?> _headerFontColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#E7E7FF").ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.NullTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#CCCCFF").ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#F7F7F7").ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#FFFFCC").ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(Color.White.ToArgb())
        }
    };

    private readonly Dictionary<BasicTemplate, HorizontalAlignment> _headerHorizontalAlignment = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.LiliacsInMistTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.MochaTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.NullTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.OceanicaTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.ProfessionalTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.RainyDayTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.SandAndSkyTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.SilverTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.SimpleTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.SlateTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.SnowyPineTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.AppleOrchardTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.AutumnTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.BlackAndBlue1Template, HorizontalAlignment.Center
        },
        {
            BasicTemplate.BlackAndBlue2Template, HorizontalAlignment.Center
        },
        {
            BasicTemplate.BrownSugarTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.ClassicTemplate, HorizontalAlignment.Center
        },
        {
            BasicTemplate.ColorfulTemplate, HorizontalAlignment.Center
        }
    };

    private readonly Dictionary<BasicTemplate, IList<BaseColor?>?> _pageSummaryRowBackgroundColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.MochaTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.NullTemplate, new List<BaseColor?>
            {
                null
            }
        },
        {
            BasicTemplate.OceanicaTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.ProfessionalTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.RainyDayTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SandAndSkyTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SilverTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SimpleTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SlateTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SnowyPineTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.AppleOrchardTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.AutumnTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.BlackAndBlue1Template, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.BlackAndBlue2Template, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.BrownSugarTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.ClassicTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.ColorfulTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        }
    };

    private readonly Dictionary<BasicTemplate, BaseColor?> _pageSummaryRowFontColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.NullTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(Color.Black.ToArgb())
        }
    };

    private readonly Dictionary<BasicTemplate, IList<BaseColor?>?> _remainingRowBackgroundColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.MochaTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.NullTemplate, new List<BaseColor?>
            {
                null
            }
        },
        {
            BasicTemplate.OceanicaTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.ProfessionalTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.RainyDayTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SandAndSkyTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SilverTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SimpleTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SlateTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.SnowyPineTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.AppleOrchardTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.AutumnTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.BlackAndBlue1Template, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.BlackAndBlue2Template, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.BrownSugarTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.ClassicTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        },
        {
            BasicTemplate.ColorfulTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#e4e9f3").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#ccd5e7").ToArgb())
            }
        }
    };

    private readonly Dictionary<BasicTemplate, BaseColor?> _remainingRowFontColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.NullTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(Color.Black.ToArgb())
        }
    };

    private readonly Dictionary<BasicTemplate, BaseColor?> _rowBackgroundColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#DEDFDE").ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#F7F7DE").ToArgb())
        },
        {
            BasicTemplate.NullTemplate, null
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#F7F6F3").ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#EEEEEE").ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.FromName(name: "LightGoldenrodYellow").ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#E3EAEB").ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#E7E7FF").ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(Color.White.ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#FFF7E7").ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#EFF3FB").ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#FFFBD6").ToArgb())
        }
    };

    private readonly Dictionary<BasicTemplate, BaseColor?> _rowFontColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.NullTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#003399").ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#4A3C8C").ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#000066").ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#330099").ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#8C4510").ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(ColorTranslator.FromHtml(htmlColor: "#333333").ToArgb())
        }
    };

    private readonly Dictionary<BasicTemplate, bool> _showGridLines = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, true
        },
        {
            BasicTemplate.LiliacsInMistTemplate, false
        },
        {
            BasicTemplate.MochaTemplate, true
        },
        {
            BasicTemplate.NullTemplate, false
        },
        {
            BasicTemplate.OceanicaTemplate, true
        },
        {
            BasicTemplate.ProfessionalTemplate, false
        },
        {
            BasicTemplate.RainyDayTemplate, false
        },
        {
            BasicTemplate.SandAndSkyTemplate, true
        },
        {
            BasicTemplate.SilverTemplate, true
        },
        {
            BasicTemplate.SimpleTemplate, false
        },
        {
            BasicTemplate.SlateTemplate, false
        },
        {
            BasicTemplate.SnowyPineTemplate, true
        },
        {
            BasicTemplate.AppleOrchardTemplate, true
        },
        {
            BasicTemplate.AutumnTemplate, true
        },
        {
            BasicTemplate.BlackAndBlue1Template, false
        },
        {
            BasicTemplate.BlackAndBlue2Template, true
        },
        {
            BasicTemplate.BrownSugarTemplate, true
        },
        {
            BasicTemplate.ClassicTemplate, false
        },
        {
            BasicTemplate.ColorfulTemplate, false
        }
    };

    private readonly Dictionary<BasicTemplate, IList<BaseColor?>?> _summaryRowBackgroundColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.MochaTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.NullTemplate, new List<BaseColor?>
            {
                null
            }
        },
        {
            BasicTemplate.OceanicaTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.ProfessionalTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.RainyDayTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.SandAndSkyTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.SilverTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.SimpleTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.SlateTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.SnowyPineTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.AppleOrchardTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.AutumnTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.BlackAndBlue1Template, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.BlackAndBlue2Template, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.BrownSugarTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.ClassicTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        },
        {
            BasicTemplate.ColorfulTemplate, new List<BaseColor?>
            {
                new(ColorTranslator.FromHtml(htmlColor: "#dce2a9").ToArgb()),
                new(ColorTranslator.FromHtml(htmlColor: "#b8c653").ToArgb())
            }
        }
    };

    private readonly Dictionary<BasicTemplate, BaseColor?> _summaryRowFontColor = new()
    {
        {
            BasicTemplate.CoverFieldTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.LiliacsInMistTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.MochaTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.NullTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.OceanicaTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ProfessionalTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.RainyDayTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SandAndSkyTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SilverTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SimpleTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SlateTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.SnowyPineTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.AppleOrchardTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.AutumnTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue1Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BlackAndBlue2Template, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.BrownSugarTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ClassicTemplate, new BaseColor(Color.Black.ToArgb())
        },
        {
            BasicTemplate.ColorfulTemplate, new BaseColor(Color.Black.ToArgb())
        }
    };

    /// <summary>
    ///     Main table's template selector
    /// </summary>
    /// <param name="basicTemplate">template's name</param>
    public BasicTemplateProvider(BasicTemplate basicTemplate) => _basicTemplate = basicTemplate;

    /// <summary>
    ///     Alternating rows background color value
    /// </summary>
    public BaseColor? AlternatingRowBackgroundColor => _alternatingRowBackgroundColor[_basicTemplate];

    /// <summary>
    ///     Alternating rows font color value
    /// </summary>
    public BaseColor? AlternatingRowFontColor => _alternatingRowFontColor[_basicTemplate];

    /// <summary>
    ///     Cells border color value
    /// </summary>
    public BaseColor? CellBorderColor => _cellBorderColor[_basicTemplate];

    /// <summary>
    ///     Main table's header background color value
    /// </summary>
    public IList<BaseColor?>? HeaderBackgroundColor => _headerBackgroundColor[_basicTemplate];

    /// <summary>
    ///     Main table's headers font color value
    /// </summary>
    public BaseColor? HeaderFontColor => _headerFontColor[_basicTemplate];

    /// <summary>
    ///     Pages summary row background color value
    /// </summary>
    public IList<BaseColor?>? PageSummaryRowBackgroundColor => _pageSummaryRowBackgroundColor[_basicTemplate];

    /// <summary>
    ///     Pages summary rows font color value
    /// </summary>
    public BaseColor? PageSummaryRowFontColor => _pageSummaryRowFontColor[_basicTemplate];

    /// <summary>
    ///     Remaining rows background color value
    /// </summary>
    public IList<BaseColor?>? PreviousPageSummaryRowBackgroundColor => _remainingRowBackgroundColor[_basicTemplate];

    /// <summary>
    ///     Remaining rows font color value
    /// </summary>
    public BaseColor? PreviousPageSummaryRowFontColor => _remainingRowFontColor[_basicTemplate];

    /// <summary>
    ///     Summary rows background color value
    /// </summary>
    public BaseColor? RowBackgroundColor => _rowBackgroundColor[_basicTemplate];

    /// <summary>
    ///     Summary rows font color value
    /// </summary>
    public BaseColor? RowFontColor => _rowFontColor[_basicTemplate];

    /// <summary>
    ///     Sets visibility of the main table's grid lines
    /// </summary>
    public bool ShowGridLines => _showGridLines[_basicTemplate];

    /// <summary>
    ///     Summary rows background color value
    /// </summary>
    public IList<BaseColor?>? SummaryRowBackgroundColor => _summaryRowBackgroundColor[_basicTemplate];

    /// <summary>
    ///     Summary rows font color value
    /// </summary>
    public BaseColor? SummaryRowFontColor => _summaryRowFontColor[_basicTemplate];

    /// <summary>
    ///     Header's caption horizontal alignment
    /// </summary>
    public HorizontalAlignment HeaderHorizontalAlignment => _headerHorizontalAlignment[_basicTemplate];
}
