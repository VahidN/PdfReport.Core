using System.Collections;
using System.Dynamic;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.DataSources;

namespace PdfRpt.Core.FluentInterface;

/// <summary>
///     Main Table DataSource Builder.
/// </summary>
public class MainTableDataSourceBuilder
{
    private readonly PdfReport _pdfReport;

    /// <summary>
    ///     ctor.
    /// </summary>
    /// <param name="pdfReport"></param>
    public MainTableDataSourceBuilder(PdfReport pdfReport) => _pdfReport = pdfReport;

    /// <summary>
    ///     Converts the XML documents data to an IEnumerable of Pdf Cells Data
    /// </summary>
    /// <param name="xmlData">XML document's content</param>
    /// <param name="descendantsXPathSelect">Descendants XPath</param>
    /// <param name="itemsXPathList">XPath list of the required items</param>
    public void Xml(string xmlData, string descendantsXPathSelect, IList<string> itemsXPathList)
        => CustomDataSource(() => new XmlDataSource(xmlData, descendantsXPathSelect, itemsXPathList));

    /// <summary>
    ///     Converts a list of strongly typed items to an IEnumerable of Pdf Cells Data.
    ///     It's useful for working with different ORM's, because final results of all them could be
    ///     a strongly typed list of data.
    /// </summary>
    /// <param name="listOfRows">list of items</param>
    /// <param name="dumpLevel">how many levels should be searched</param>
    public void StronglyTypedList<T>(IEnumerable<T> listOfRows, int dumpLevel = 2)
        where T : class
        => CustomDataSource(() => new StronglyTypedListDataSource<T>(listOfRows, dumpLevel));

    /// <summary>
    ///     Converts the result of the CrosstabExtension.Pivot method to an IEnumerable of Pdf Cells Data
    /// </summary>
    /// <param name="source">Result of the CrosstabExtension.Pivot method</param>
    /// <param name="topFieldsAreVariableInEachRow">
    ///     Indicates whether top fields should be prepopulated before starting the
    ///     main table's rendering or not
    /// </param>
    /// <param name="dumpLevel">how many levels should be searched</param>
    public void Crosstab(IEnumerable source, bool topFieldsAreVariableInEachRow = false, int dumpLevel = 2)
        => CustomDataSource(() => new CrosstabDataSource(source, topFieldsAreVariableInEachRow, dumpLevel));

    /// <summary>
    ///     Converts a list of anonymous type items to an IEnumerable of Pdf Cells Data.
    /// </summary>
    /// <param name="listOfRows">list of items</param>
    /// <param name="dumpLevel">how many levels should be searched</param>
    public void AnonymousTypeList(IEnumerable listOfRows, int dumpLevel = 2)
        => CustomDataSource(() => new AnonymousTypeListDataSource(listOfRows, dumpLevel));

    /// <summary>
    ///     Converts a collection of dynamic ExpandoObjects to an IEnumerable of Pdf Cells Data.
    /// </summary>
    /// <param name="listOfRows">list of items</param>
    public void DynamicData(IEnumerable<ExpandoObject> listOfRows)
        => CustomDataSource(() => new DynamicDataSource(listOfRows));

    /// <summary>
    ///     Main table's data source. The data to render.
    /// </summary>
    /// <param name="mainTableDataSource">Main table's data source</param>
    public void CustomDataSource(Func<IDataSource> mainTableDataSource)
        => _pdfReport.DataBuilder.SetMainTableDataSource(mainTableDataSource);
}
