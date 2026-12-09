using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.DataAnnotations;

/// <summary>
///     Defining how a property of MainTableDataSource should be rendered as a column's cell.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class CustomAggregateFunctionAttribute : Attribute
{
    /// <summary>
    ///     Defining how a property of MainTableDataSource should be rendered as a column's cell.
    /// </summary>
    /// <param name="aggregateFunctionType">A typeof(IAggregateFunction) value, such as typeof(Sum).</param>
    public CustomAggregateFunctionAttribute(Type aggregateFunctionType)
    {
        if (aggregateFunctionType == null)
        {
            throw new ArgumentNullException(nameof(aggregateFunctionType));
        }

#if NET40
        if (!aggregateFunctionType.GetInterfaces().Contains(typeof(IAggregateFunction)))
#else
        if (!aggregateFunctionType.GetTypeInfo().GetInterfaces().Contains(typeof(IAggregateFunction)))
#endif
        {
            throw new ArgumentException(message: "The aggregateFunctionType Type must typeof(IAggregateFunction).",
                nameof(aggregateFunctionType));
        }

        if (aggregateFunctionType.GetConstructor(Type.EmptyTypes) == null)
        {
            throw new ArgumentException(
                message: "The aggregateFunctionType type must declare a public parameterless consructor.",
                nameof(aggregateFunctionType));
        }

        AggregateFunctionType = aggregateFunctionType;
    }

    /// <summary>
    ///     A typeof(IAggregateFunction) value.
    /// </summary>
    public Type AggregateFunctionType { get; }
}
