using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.DataAnnotations;

/// <summary>
///     Defining how a property of MainTableDataSource should be rendered as a column's cell.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ColumnItemsTemplateAttribute : Attribute
{
    /// <summary>
    ///     Defining how a property of MainTableDataSource should be rendered as a column's cell.
    /// </summary>
    /// <param name="templateType">A typeof(IPdfColumnItemsTemplate) value, such as typeof(TextBlockField).</param>
    public ColumnItemsTemplateAttribute(Type templateType)
    {
        if (templateType == null)
        {
            throw new ArgumentNullException(nameof(templateType));
        }

        if (!templateType.GetInterfaces().Contains(typeof(IColumnItemsTemplate)))
        {
            throw new ArgumentException(message: "The templateType Type must typeof(IPdfColumnItemsTemplate).",
                nameof(templateType));
        }

        if (templateType.GetConstructor(Type.EmptyTypes) == null)
        {
            throw new ArgumentException(
                message: "The templateType type must declare a public parameterless consructor.", nameof(templateType));
        }

        TemplateType = templateType;
    }

    /// <summary>
    ///     A typeof(IPdfColumnItemsTemplate) value, such as typeof(TextBlockField).
    /// </summary>
    public Type TemplateType { get; }
}
