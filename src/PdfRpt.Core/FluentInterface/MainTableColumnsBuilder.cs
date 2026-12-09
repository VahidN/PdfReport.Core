using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     MainTable Columns Builder Class.
/// </summary>
public class MainTableColumnsBuilder
{
    /// <summary>
    ///     ctor.
    /// </summary>
    public MainTableColumnsBuilder() => PdfColumns = new List<ColumnAttributes>();

    /// <summary>
    ///     Defining how a property of MainTableDataSource should be rendered as a column's cell.
    /// </summary>
    internal IList<ColumnAttributes> PdfColumns { get; }

    /// <summary>
    ///     Column Builder
    /// </summary>
    /// <param name="pdfColumnAttributesBuilder"></param>
    public void AddColumn(Action<ColumnAttributesBuilder> pdfColumnAttributesBuilder)
    {
        if (pdfColumnAttributesBuilder is null)
        {
            throw new ArgumentNullException(nameof(pdfColumnAttributesBuilder));
        }

        var builder = new ColumnAttributesBuilder();
        pdfColumnAttributesBuilder(builder);
        PdfColumns.Add(builder.PdfColumnAttributes);
    }
}
