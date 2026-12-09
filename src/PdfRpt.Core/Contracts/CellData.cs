using PdfRpt.Core.Helper;

namespace PdfRpt.Core.Contracts;

/// <summary>
///     A class to hold data of the main table's cells
/// </summary>
[DebuggerDisplay(value: "{PropertyIndex} - {PropertyName} - {PropertyValue} - {FormattedValue}")]
public class CellData
{
    /// <summary>
    ///     Property index of the current cell
    /// </summary>
    public int PropertyIndex { get; set; }

    /// <summary>
    ///     Property name of the current cell
    /// </summary>
    public required string PropertyName { get; set; }

    /// <summary>
    ///     Property value of the current cell
    /// </summary>
    public object? PropertyValue { get; set; }

    /// <summary>
    ///     Type of the property.
    /// </summary>
    public Type? PropertyType { get; set; }

    /// <summary>
    ///     Formatted Property value of the current cell
    /// </summary>
    public string? FormattedValue { get; set; }

    /// <summary>
    ///     Determines whether PropertyName of the instance and another specified object have the same string value.
    /// </summary>
    /// <typeparam name="TEntity">The type of the entity (interface or class).</typeparam>
    /// <param name="expression">The expression returning the entity property, in the form x =&gt; x.Id</param>
    /// <returns>true or false</returns>
    public bool PropertyNameEquals<TEntity>(Expression<Func<TEntity, object?>> expression)
        => PropertyName.Equals(PropertyHelper.Name(expression), StringComparison.Ordinal);
}
