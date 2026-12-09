using System.ComponentModel;
using System.Text;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.DataAnnotations;
using PdfRpt.Core.DataSources;

namespace PdfRpt.Core.Helper;

/// <summary>
///     Processing custom data annotations.
/// </summary>
public static class PropertyDataAnnotations
{
    /// <summary>
    ///     Returns PdfRptColumnAggregateFunctionAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>AggregateFunction</returns>
    public static AggregateFunction? GetAggregateFunctionAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var aggregateFunction = info.GetCustomAttributes(inherit: true)
            .OfType<AggregateFunctionAttribute>()
            .FirstOrDefault();

        if (aggregateFunction is null)
        {
            return null;
        }

        return aggregateFunction.AggregateFunction;
    }

    /// <summary>
    ///     Returns PdfRptColumnCellsHorizontalAlignmentAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>CellsHorizontalAlignment</returns>
    public static HorizontalAlignment? GetCellsHorizontalAlignmentAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var cellsHorizontalAlignment = info.GetCustomAttributes(inherit: true)
            .OfType<CellsHorizontalAlignmentAttribute>()
            .FirstOrDefault();

        if (cellsHorizontalAlignment is null)
        {
            return null;
        }

        return cellsHorizontalAlignment.CellsHorizontalAlignment;
    }

    /// <summary>
    ///     Returns PdfRptColumnIsVisibleAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>IsVisible</returns>
    public static bool? GetColumnIsVisibleAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var columnIsVisible = info.GetCustomAttributes(inherit: true).OfType<IsVisibleAttribute>().FirstOrDefault();

        if (columnIsVisible is null)
        {
            return null;
        }

        return columnIsVisible.IsVisible;
    }

    /// <summary>
    ///     Returns PdfRptColumnOrderAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>Order</returns>
    public static int? GetColumnOrderAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var columnOrder = info.GetCustomAttributes(inherit: true).OfType<OrderAttribute>().FirstOrDefault();

        if (columnOrder is null)
        {
            return null;
        }

        return columnOrder.Order;
    }

    /// <summary>
    ///     Returns PdfRptColumnPdfRptColumnWidthAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>Width</returns>
    public static float? GetColumnWidthAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var columnWidth = info.GetCustomAttributes(inherit: true).OfType<WidthAttribute>().FirstOrDefault();

        if (columnWidth is null)
        {
            return null;
        }

        return columnWidth.Width;
    }

    /// <summary>
    ///     Returns PdfRptColumnPropertyNameAttribute data.
    ///     Processing order is checking PdfRptColumnPropertyNameAttribute first, then DisplayNameAttribute and finally
    ///     DescriptionAttribute.
    ///     If none of these is available, the actual property name will be returned.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>PropertyName</returns>
    public static string? GetColumnPropertyNameAttribute(this MemberInfo info)
    {
        var columnPropertyName =
            info?.GetCustomAttributes(inherit: true).OfType<PropertyNameAttribute>().FirstOrDefault();

        if (columnPropertyName is not null)
        {
            return columnPropertyName.PropertyName;
        }

        var displayName = info?.GetCustomAttributes(inherit: true).OfType<DisplayNameAttribute>().FirstOrDefault();

        if (displayName is not null)
        {
            return displayName.DisplayName;
        }

        var description = info?.GetCustomAttributes(inherit: true).OfType<DescriptionAttribute>().FirstOrDefault();

        if (description is not null)
        {
            return description.Description;
        }

        var display = info?.GetCustomAttributes(inherit: true).OfType<DisplayAttribute>().FirstOrDefault();

        if (display is not null)
        {
            return display.Name;
        }

        return null;
    }

    /// <summary>
    ///     Getting string attribute of Enum's value.
    ///     Processing order is checking DisplayNameAttribute first and then DescriptionAttribute.
    ///     If none of these is available, value.ToString() will be returned.
    /// </summary>
    /// <param name="flags">enum value</param>
    /// <returns>string attribute of Enum's value</returns>
    public static string? GetEnumStringValue(this Enum flags)
    {
        if (flags is null)
        {
            throw new ArgumentNullException(nameof(flags));
        }

#if NET40
        if (Attribute.IsDefined(flags.GetType(), typeof(FlagsAttribute)))
#else
        if (flags.GetType().GetTypeInfo().GetCustomAttributes(inherit: true).OfType<FlagsAttribute>().Any())
#endif
        {
            var text = getEnumFlagsText(flags);

            if (!string.IsNullOrWhiteSpace(text))
            {
                return text;
            }
        }

        return getEnumValueText(flags);
    }

    private static string getEnumFlagsText(Enum flags)
    {
        if (flags is null)
        {
            throw new ArgumentNullException(nameof(flags));
        }

        const char leftToRightSeparator = ',';
        const char rightToRightSeparator = '،';

        var sb = new StringBuilder();

        foreach (var value in Enum.GetValues(flags.GetType()))
        {
            var @enum = (Enum)value;

            if (flags.HasFlag(@enum) && Convert.ToInt64(@enum, CultureInfo.InvariantCulture) != 0)
            {
                var text = getEnumValueText(@enum);

                if (text is null)
                {
                    continue;
                }

                var separator = text.ContainsRtlText() ? rightToRightSeparator : leftToRightSeparator;
                sb.Append(text).Append(separator).Append(value: ' ');
            }
        }

        return sb.ToString().Trim().TrimEnd(leftToRightSeparator).TrimEnd(rightToRightSeparator);
    }

    private static string? getEnumValueText(Enum value)
    {
        var text = value.ToString();
        var info = value.GetType().GetField(text);

        var description = info?.GetCustomAttributes(inherit: true).OfType<DescriptionAttribute>().FirstOrDefault();

        if (description is not null)
        {
            return description.Description;
        }

        var displayName = info?.GetCustomAttributes(inherit: true).OfType<DisplayNameAttribute>().FirstOrDefault();

        if (displayName is not null)
        {
            return displayName.DisplayName;
        }

        var display = info?.GetCustomAttributes(inherit: true).OfType<DisplayAttribute>().FirstOrDefault();

        if (display is not null)
        {
            return display.Name;
        }

        return text;
    }

    /// <summary>
    ///     Returns DisplayFormatAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>NullDisplayText</returns>
    public static string? GetNullDisplayTextAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var displayFormat = info.GetCustomAttributes(inherit: true).OfType<DisplayFormatAttribute>().FirstOrDefault();

        if (displayFormat is null)
        {
            return "";
        }

        return displayFormat.NullDisplayText;
    }

    /// <summary>
    ///     Returns DisplayFormatAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>DataFormatString</returns>
    public static string? GetDataFormatStringAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var displayFormat = info.GetCustomAttributes(inherit: true).OfType<DisplayFormatAttribute>().FirstOrDefault();

        if (displayFormat is null)
        {
            return "";
        }

        return displayFormat.DataFormatString;
    }

    /// <summary>
    ///     Determines whether a IPdfReportDataSource is type of StronglyTypedListDataSource or not.
    /// </summary>
    /// <param name="bodyDataSource">data source</param>
    /// <returns>true/false</returns>
    public static bool IsStronglyTypedListDataSource(this IDataSource bodyDataSource)
    {
        if (bodyDataSource is null)
        {
            throw new ArgumentNullException(nameof(bodyDataSource));
        }

        var baseType = bodyDataSource.GetType();
#if NET40
        if (!baseType.IsGenericType)
        {
            return false;
        }
#else
        if (!baseType.GetTypeInfo().IsGenericType)
        {
            return false;
        }
#endif
        return baseType.GetGenericTypeDefinition() == typeof(StronglyTypedListDataSource<>);
    }

    /// <summary>
    ///     Gets PropertiesInfo[] Of StronglyTypedListDataSource.
    /// </summary>
    /// <param name="bodyDataSource">data source</param>
    /// <returns>properties list</returns>
    public static PropertyInfo[]? GetPropertiesInfoOfStronglyTypedListDataSource(this IDataSource bodyDataSource)
    {
        if (bodyDataSource is null)
        {
            throw new ArgumentNullException(nameof(bodyDataSource));
        }

        if (!bodyDataSource.IsStronglyTypedListDataSource())
        {
            return null;
        }

        var genericType = bodyDataSource.GetType();
        var genericArguments = genericType.GetGenericArguments();
        var objectType = genericArguments[0];

        return objectType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
    }

    /// <summary>
    ///     Gets FieldInfo[] Of StronglyTypedListDataSource
    /// </summary>
    /// <param name="bodyDataSource">data source</param>
    /// <returns>Fields Info</returns>
    public static FieldInfo[]? GetFieldsInfoOfStronglyTypedListDataSource(this IDataSource bodyDataSource)
    {
        if (!bodyDataSource.IsStronglyTypedListDataSource())
        {
            return null;
        }

        var genericType = bodyDataSource.GetType();
        var genericArguments = genericType.GetGenericArguments();
        var objectType = genericArguments[0];

        return objectType.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
    }

    /// <summary>
    ///     Returns ColumnTemplateAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>A typeof(IPdfColumnItemsTemplate) value.</returns>
    public static Type? GetPdfRptColumnTemplateAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var templateType = info.GetCustomAttributes(inherit: true)
            .OfType<ColumnItemsTemplateAttribute>()
            .FirstOrDefault();

        if (templateType is null)
        {
            return null;
        }

        return templateType.TemplateType;
    }

    /// <summary>
    ///     Returns PdfRptColumnCustomAggregateFunctionAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>A typeof(IAggregateFunction) value.</returns>
    public static Type? GetPdfRptColumnCustomAggregateFunctionAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var aggregateFunctionType = info.GetCustomAttributes(inherit: true)
            .OfType<CustomAggregateFunctionAttribute>()
            .FirstOrDefault();

        if (aggregateFunctionType is null)
        {
            return null;
        }

        return aggregateFunctionType.AggregateFunctionType;
    }

    /// <summary>
    ///     Returns PdfRptColumnIsVisibleAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>IsCalculated</returns>
    public static bool? GetColumnIsCalculatedFieldAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var isCalculatedField = info.GetCustomAttributes(inherit: true)
            .OfType<IsCalculatedFieldAttribute>()
            .FirstOrDefault();

        if (isCalculatedField is null)
        {
            return null;
        }

        return isCalculatedField.IsCalculated;
    }

    /// <summary>
    ///     Returns CalculatedFieldFormulaAttribute data.
    /// </summary>
    /// <param name="fieldsInfo">current object's FieldInfo[]</param>
    /// <param name="forPropertyName">corresponding property</param>
    /// <returns>CalculatedFieldFormula</returns>
    public static Func<IList<CellData>?, object?>? GetCalculatedFieldFormulaAttribute(this FieldInfo[]? fieldsInfo,
        string forPropertyName)
    {
        if (fieldsInfo is null)
        {
            return null;
        }

        foreach (var info in fieldsInfo)
        {
            var attr = info.GetCustomAttributes(inherit: true)
                .OfType<CalculatedFieldFormulaAttribute>()
                .FirstOrDefault(a => a.PropertyName == forPropertyName);

            if (attr is null)
            {
                continue;
            }

            var attributeValue = info.GetValue(obj: null);

            return attributeValue as Func<IList<CellData>?, object?>;
        }

        return null;
    }

    /// <summary>
    ///     Returns IncludeInGroupingAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>IncludeInGrouping</returns>
    public static bool? GetColumnIncludeInGroupingAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var includeInGroupingAttr =
            info.GetCustomAttributes(inherit: true).OfType<IncludeInGroupingAttribute>().FirstOrDefault();

        if (includeInGroupingAttr is null)
        {
            return null;
        }

        return includeInGroupingAttr.IncludeInGrouping;
    }

    /// <summary>
    ///     Returns IncludedGroupFieldEqualityComparerAttribute data.
    /// </summary>
    /// <param name="fieldsInfo">current object's FieldInfo[]</param>
    /// <param name="forPropertyName">corresponding property</param>
    /// <returns>IncludedGroupFieldEqualityComparer</returns>
    public static Func<object?, object?, bool>? GetIncludedGroupFieldEqualityComparerAttribute(
        this FieldInfo[]? fieldsInfo, string forPropertyName)
    {
        if (fieldsInfo is null)
        {
            return null;
        }

        foreach (var info in fieldsInfo)
        {
            var attr = info.GetCustomAttributes(inherit: true)
                .OfType<IncludedGroupFieldEqualityComparerAttribute>()
                .FirstOrDefault(a => a.PropertyName == forPropertyName);

            if (attr is null)
            {
                continue;
            }

            var attributeValue = info.GetValue(obj: null);

            return attributeValue as Func<object?, object?, bool>;
        }

        return null;
    }

    /// <summary>
    ///     Returns FixedHeightAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>FixedHeight</returns>
    public static float? GetFixedHeightAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var fixedHeight = info.GetCustomAttributes(inherit: true).OfType<FixedHeightAttribute>().FirstOrDefault();

        if (fixedHeight is null)
        {
            return null;
        }

        return fixedHeight.FixedHeight;
    }

    /// <summary>
    ///     Returns MinimumHeightAttribute data.
    /// </summary>
    /// <param name="info">Property metadata info</param>
    /// <returns>MinimumHeight</returns>
    public static float? GetMinimumHeightAttribute(this MemberInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        var minimumHeight = info.GetCustomAttributes(inherit: true).OfType<MinimumHeightAttribute>().FirstOrDefault();

        if (minimumHeight is null)
        {
            return null;
        }

        return minimumHeight.MinimumHeight;
    }
}
