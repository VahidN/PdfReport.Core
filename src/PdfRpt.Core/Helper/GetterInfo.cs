namespace PdfRpt.Core.Helper;

/// <summary>
///     Getter method's info.
/// </summary>
public class GetterInfo
{
    /// <summary>
    ///     Property/Field's Getter method.
    /// </summary>
    public Func<object, object>? GetterFunc { get; set; }

    /// <summary>
    ///     Obtains information about the attributes of a member and provides access.
    /// </summary>
    public MemberInfo? MemberInfo { get; set; }

    /// <summary>
    ///     Property/Field's name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    ///     Property/Field's Type.
    /// </summary>
    public Type? PropertyType { get; set; }
}
