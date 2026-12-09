using System.Xml.Linq;
using System.Xml.XPath;
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.DataSources;

/// <summary>
///     XML DataSource class
/// </summary>
public class XmlDataSource : IDataSource
{
    private readonly string _descendantsXPath;
    private readonly IList<string> _xPathList;
    private readonly string _xml;
    private int _index;

    /// <summary>
    ///     Converts the XML documents data to an IEnumerable of Pdf Cells Data
    /// </summary>
    /// <param name="xml">XML document's content</param>
    /// <param name="descendantsXPathSelect">Descendants XPath</param>
    /// <param name="itemsXPathList">XPath list of the required items</param>
    public XmlDataSource(string xml, string descendantsXPathSelect, IList<string> itemsXPathList)
    {
        _xml = xml;
        _xPathList = itemsXPathList;
        _descendantsXPath = descendantsXPathSelect;
    }

    // Public Methods (1)

    /// <summary>
    ///     The data to render.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<IList<CellData>> Rows()
    {
        using var reader = new StringReader(_xml);

        var xDoc = XDocument.Load(reader);

        foreach (var el in xDoc.XPathSelectElements(_descendantsXPath))
        {
            var pdfCellData = new List<CellData>();

            foreach (var item in _xPathList)
            {
                var value = "";

                var dataEval = (IEnumerable<object>)el.XPathEvaluate(item);
                var data = dataEval.FirstOrDefault();

                value = data switch
                {
                    XAttribute attribute => attribute.Value,
                    XElement element => element.Value,
                    _ => value
                };

                pdfCellData.Add(new CellData
                {
                    PropertyName = item,
                    PropertyValue = value,
                    PropertyIndex = _index++,
                    PropertyType = value?.GetType()
                });
            }

            yield return pdfCellData;
        }
    }
}
