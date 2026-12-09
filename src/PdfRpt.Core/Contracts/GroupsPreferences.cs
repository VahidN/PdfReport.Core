namespace PdfRpt.Core.Contracts;

/// <summary>
///     Groups Preferences.
/// </summary>
public class GroupsPreferences
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public GroupsPreferences()
    {
        SpacingBeforeAllGroupsSummary = 15f;
        NewGroupAvailableSpacingThreshold = 150f;
        ShowAllGroupsSummaryRow = true;
    }

    /// <summary>
    ///     Sets the GroupType.
    /// </summary>
    public GroupType GroupType { get; set; }

    /// <summary>
    ///     If true, each group will be printed on a new page.
    /// </summary>
    public bool ShowOneGroupPerPage { get; set; }

    /// <summary>
    ///     Sets the visibility of the each group's main table's header row.
    /// </summary>
    public bool RepeatHeaderRowPerGroup { get; set; }

    /// <summary>
    ///     If set to false and GroupType is set to IncludeGroupingColumns,
    ///     only first row of the each group will show the grouping properties values.
    ///     If GroupType is set to HideGroupingColumns, this property will be ignored.
    /// </summary>
    public bool ShowGroupingPropertiesInAllRows { get; set; }

    /// <summary>
    ///     Spacing before the main table. Its default value is 15f.
    /// </summary>
    public float SpacingBeforeAllGroupsSummary { get; set; }

    /// <summary>
    ///     Spacing after the main table.
    /// </summary>
    public float SpacingAfterAllGroupsSummary { get; set; }

    /// <summary>
    ///     Starts a new page if there's not enough room for the new group at the end of the page.
    ///     Its default value is 150f. Set it to zero to ignore this rule.
    /// </summary>
    public float NewGroupAvailableSpacingThreshold { get; set; }

    /// <summary>
    ///     Indicates visibility of the groups SummaryRows
    ///     Its default value is true
    /// </summary>
    public bool ShowAllGroupsSummaryRow { get; set; }

    /// <summary>
    ///     Sets the visibility of the each group's main table's header row per each page
    /// </summary>
    public bool RepeatGroupHeaderRowPerPage { get; set; }
}
