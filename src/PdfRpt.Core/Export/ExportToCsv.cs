using System.Text;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;
#if NET40
using PdfRpt.Core.Core.Helper;
#endif

namespace PdfRpt.Core.Export;

/// <summary>
///     CSV DataExporter
/// </summary>
public class ExportToCsv : IDataExporter
{
    private readonly StringBuilder _sb;
    private IList<ColumnAttributes>? _pdfColumnsAttributes;

    /// <summary>
    ///     ctor.
    /// </summary>
    public ExportToCsv() => _sb = new StringBuilder();

    /// <summary>
    ///     Sets or gets the produced file's description.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    ///     Sets or gets the produced file's name.
    /// </summary>
    public string? FileName { get; set; }

    // Public Methods 

    /// <summary>
    ///     Fires before closing the document
    /// </summary>
    /// <returns>returns the final produced file stream</returns>
    public byte[] ClosingDocument() => Encoding.UTF8.GetBytes(_sb.ToString());

    /// <summary>
    ///     Fires when the document is opened.
    /// </summary>
    /// <param name="pdfColumnsAttributes">Sets columns definitions of the current report at startup</param>
    /// <param name="documentPreferences">Document settings.</param>
    public void DocumentOpened(IList<ColumnAttributes>? pdfColumnsAttributes, DocumentPreferences documentPreferences)
    {
        _pdfColumnsAttributes = pdfColumnsAttributes;
        initWriter();
    }

    /// <summary>
    ///     Fires after adding a row to the main table.
    /// </summary>
    /// <param name="cellsData">cells data</param>
    /// <param name="isNewGroupStarted">Indicates starting a new group</param>
    public void RowAdded(IList<CellData> cellsData, bool isNewGroupStarted)
    {
        if (cellsData is null)
        {
            throw new ArgumentNullException(nameof(cellsData));
        }

        foreach (var item in cellsData)
        {
            if (isByteArray(item))
            {
                _sb.Append(makeValueCsvFriendly(value: "[BLOB]")).Append(value: ',');
            }
            else if (!string.IsNullOrEmpty(item.FormattedValue))
            {
                _sb.Append(makeValueCsvFriendly(item.FormattedValue.ToSafeString())).Append(value: ',');
            }
            else
            {
                _sb.Append(makeValueCsvFriendly(item.PropertyValue)).Append(value: ',');
            }
        }

        _sb.AppendLine();
    }

    // Private Methods

    private void initWriter()
    {
        foreach (var field in _pdfColumnsAttributes?.Select(x => x.PropertyName).ToList() ?? [])
        {
            _sb.Append(makeValueCsvFriendly(field)).Append(value: ',');
        }

        _sb.AppendLine();
    }

    private static bool isByteArray(CellData item)
        => item.PropertyValue is not null && item.PropertyValue.GetType() == typeof(byte[]);

    private static string makeValueCsvFriendly(object? value)
    {
        if (value is null)
        {
            return "";
        }

        if (value is DateTime dateTime)
        {
            if (dateTime.TimeOfDay.TotalSeconds.ApproxEquals(d2: 0))
            {
                return dateTime.ToString(format: "yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            return dateTime.ToString(format: "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }

        var output = Invariant($"{value}");

        if (output.Contains(value: ",", StringComparison.Ordinal) ||
            output.Contains(value: "\"", StringComparison.Ordinal))
        {
            output = $"\"{output.Replace(oldValue: "\"", newValue: "\"\"", StringComparison.Ordinal)}\"";
        }

        return output;
    }
}
