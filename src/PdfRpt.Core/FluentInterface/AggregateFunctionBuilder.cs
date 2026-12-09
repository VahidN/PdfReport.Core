using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Aggregate Function Builder Class
/// </summary>
public class AggregateFunctionBuilder
{
    /// <summary>
    ///     Gets the Aggregate Function
    /// </summary>
    internal IAggregateFunction? AggregateFunction { get; private set; }

    /// <summary>
    ///     Custom Aggregate Function
    ///     It can be null.
    /// </summary>
    public void CustomAggregateFunction(IAggregateFunction? aggregateFunction) => AggregateFunction = aggregateFunction;

    /// <summary>
    ///     Fires before rendering of this cell.
    ///     Now you have time to manipulate the received object and apply your custom formatting function.
    ///     It can be null.
    /// </summary>
    public void DisplayFormatFormula(Func<object?, string?>? formula)
        => AggregateFunction?.DisplayFormatFormula = formula;

    /// <summary>
    ///     A set of a predefined aggregate functions.
    ///     It only works with numbers. If you want to apply it on other data types, you need to create your own
    ///     AggregateFunction by implementing the IAggregateFunc.
    /// </summary>
    public void NumericAggregateFunction(AggregateFunction aggregateFunction)
        => AggregateFunction = new AggregateProvider(aggregateFunction);
}
