using System.ComponentModel;
using PdfRpt.Core.Aggregates.Numbers;
using PdfRpt.Core.ColumnsItemsTemplates;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.DataAnnotations;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.FunctionalTests.Models;

public class PersonInfo
{
    [CalculatedFieldFormula(nameof(CalculatedField))]
#pragma warning disable CA2211,MA0069
    public static Func<IList<CellData>?, object> CalculatedFieldFormula = list =>
#pragma warning restore CA2211,MA0069

    {
        if (list is null)
        {
            return "";
        }

        var salary = (int?)list.GetValueOf<PersonInfo>(x => x.Salary) ?? 0;

        return salary * 0.8;
    }; //Note: It's a static field, not a property.

    [IsVisible(isVisible: false)]
    public int Id { get; set; }

    [DisplayName(displayName: "User name")]

    //Note: If you don't specify the ColumnItemsTemplate, a new TextBlockField() will be used automatically.
    [ColumnItemsTemplate(typeof(TextBlockField))]
    public string? Name { get; set; }

    [DisplayName(displayName: "Job title")]
    public JobTitle JobTitle { get; set; }

    [DisplayName(displayName: "Date of birth")]
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
    public DateTime DateOfBirth { get; set; }

    [DisplayName(displayName: "Date of death")]
    [DisplayFormat(NullDisplayText = "-", DataFormatString = "{0:MM/dd/yyyy}")]
    public DateTime? DateOfDeath { get; set; }

    [DisplayFormat(DataFormatString = "{0:n0}")]
    [CustomAggregateFunction(typeof(Sum))]
    public int Salary { get; set; }

    [IsCalculatedField(isCalculated: true)]
    [DisplayName(displayName: "Calculated Field")]
    [DisplayFormat(DataFormatString = "{0:n0}")]
    [AggregateFunction(AggregateFunction.Sum)]
    public string? CalculatedField { get; set; }

    //and for .... [IncludeInGrouping(true)]
    /*[IncludedGroupFieldEqualityComparer("CalculatedField")]
    public static Func<object, object, bool> IncludedGroupFieldEqualityComparer =
                                                (val1, val2) =>
                                                {
                                                    if (val1 == null && val2 == null) return true;
                                                    if (val1 == null || val2 == null) return false;
                                                    return val1.ToString() == val2.ToString();
                                                };//Note: It's a static field, not a property.*/
}
