namespace PdfRpt.Core.Contracts;

/// <summary>
///     Main table's cells and rows events
/// </summary>
public class Events
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public Events()
    {
        PageTableAdded = delegate { };
        DataSourceIsEmpty = delegate { };
        CellAdded = delegate { };
        CellCreated = delegate { };
        DocumentClosing = delegate { };
        DocumentOpened = delegate { };
        GroupAdded = delegate { };
        MainTableAdded = delegate { };
        MainTableCreated = delegate { };
        RowAdded = delegate { };
        RowStarted = delegate { };
        ShouldSkipRow = delegate { return false; };
        ShouldSkipHeader = delegate { return false; };
        ShouldSkipFooter = delegate { return false; };
    }

    /// <summary>
    ///     Fires when there's no data to render
    /// </summary>
    public Action<EventsArguments> DataSourceIsEmpty { get; set; }

    /// <summary>
    ///     Fires after a cell has been added.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> CellAdded { get; set; }

    /// <summary>
    ///     Fires when a cell is created.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> CellCreated { get; set; }

    /// <summary>
    ///     Fires before closing the Document.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> DocumentClosing { get; set; }

    /// <summary>
    ///     Fires when Document is created.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> DocumentOpened { get; set; }

    /// <summary>
    ///     Fires after a group has been added.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> GroupAdded { get; set; }

    /// <summary>
    ///     Fires after MainTable has been added.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> MainTableAdded { get; set; }

    /// <summary>
    ///     Fires when MainTable is created.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> MainTableCreated { get; set; }

    /// <summary>
    ///     Fires after a row has been added.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> RowAdded { get; set; }

    /// <summary>
    ///     Fires before a row has been added.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> RowStarted { get; set; }

    /// <summary>
    ///     Fires before RowStartedEvent when the RowType is DataTableRow.
    ///     Now you will have time to inject your custom and calculated rows between the predefined rows.
    ///     Please note that your returned IList of PdfCellData should contain all of the field names
    ///     of the actual data source.
    ///     It can be null to stop processing.
    /// </summary>
    public Func<EventsArguments, IList<IList<CellData>>>? RowStartedInjectCustomRows { get; set; }

    /// <summary>
    ///     Fires after RowAddedEvent when the RowType is DataTableRow.
    ///     Now you will have time to inject your custom and calculated rows between the predefined rows.
    ///     Please note that your returned IList of PdfCellData should contain all of the field names
    ///     of the actual data source.
    ///     It can be null to stop processing.
    /// </summary>
    public Func<EventsArguments, IList<IList<CellData>>>? RowAddedInjectCustomRows { get; set; }

    /// <summary>
    ///     Fires after each part of the MainTable has been added to the current page.
    /// </summary>
    /// <returns></returns>
    public Action<EventsArguments> PageTableAdded { get; set; }

    /// <summary>
    ///     Fires before a row has been added.
    /// </summary>
    /// <returns>return true to skip adding this row.</returns>
    public Func<EventsArguments, bool> ShouldSkipRow { get; set; }

    /// <summary>
    ///     Fires before a header row has been added.
    /// </summary>
    /// <returns>return true to skip adding this row.</returns>
    public Func<EventsArguments, bool> ShouldSkipHeader { get; set; }

    /// <summary>
    ///     Fires before a footer row has been added.
    /// </summary>
    /// <returns>return true to skip adding this row.</returns>
    public Func<EventsArguments, bool> ShouldSkipFooter { get; set; }
}
