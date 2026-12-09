using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.DataAnnotations;

/// <summary>
///     Defining how a property of MainTableDataSource should be rendered as a column's cell.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AggregateFunctionAttribute : Attribute
{
    /// <summary>
    ///     Defining how a property of MainTableDataSource should be rendered as a column's cell.
    /// </summary>
    /// <param name="aggregateFunction">Using predefined aggregate functions.</param>
    public AggregateFunctionAttribute(AggregateFunction aggregateFunction) => AggregateFunction = aggregateFunction;

    /// <summary>
    ///     Using predefined aggregate functions.
    /// </summary>
    public AggregateFunction AggregateFunction { get; }
}
