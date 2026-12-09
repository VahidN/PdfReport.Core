using System.Text;
using System.Xml;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.Export;

/// <summary>
///     XML DataExporter
/// </summary>
public sealed class ExportToXml : IDataExporter, IDisposable
{
    private XmlWriter? _xmlWriter;

    private MemoryStream MemoryStream => field ??= new MemoryStream();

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
    public byte[]? ClosingDocument()
    {
        closeWriter();

        return MemoryStream?.ToArray();
    }

    /// <summary>
    ///     Fires when the document is opened.
    /// </summary>
    /// <param name="pdfColumnsAttributes">Sets columns definitions of the current report at startup</param>
    /// <param name="documentPreferences">Document settings.</param>
    public void DocumentOpened(IList<ColumnAttributes> pdfColumnsAttributes, DocumentPreferences documentPreferences)
        => initWriter();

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

        if (_xmlWriter is null)
        {
            throw new InvalidOperationException(message: "_xmlWriter is null.");
        }

        _xmlWriter.WriteStartElement(localName: "Record");

        foreach (var item in cellsData)
        {
            var name = XmlConvert.EncodeLocalName(item.PropertyName);

            if (isByteArray(item))
            {
                _xmlWriter.WriteElementString(name, value: "[BLOB]");
            }
            else if (!string.IsNullOrEmpty(item.FormattedValue))
            {
                _xmlWriter.WriteElementString(name, item.FormattedValue.ToSafeString());
            }
            else
            {
                _xmlWriter.WriteElementString(name, item.PropertyValue.ToSafeString());
            }
        }

        _xmlWriter.WriteEndElement();
    }

    public void Dispose() => _xmlWriter?.Dispose();

    // Private Methods

    private void closeWriter()
    {
        _xmlWriter?.WriteEndElement();
        _xmlWriter?.WriteEndDocument();
        _xmlWriter?.Flush();
    }

    private void initWriter()
    {
        var wSettings = new XmlWriterSettings
        {
            Indent = true,
            Encoding = Encoding.UTF8,
            CheckCharacters = true
        };

        _xmlWriter?.Dispose();

        _xmlWriter = XmlWriter.Create(MemoryStream, wSettings);
        _xmlWriter.WriteStartDocument();

        // Write the root node
        _xmlWriter.WriteStartElement(localName: "ArrayOfRecords");
    }

    private static bool isByteArray(CellData item)
        => item.PropertyValue is not null && item.PropertyValue.GetType() == typeof(byte[]);
}
