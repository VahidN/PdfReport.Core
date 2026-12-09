using System.Collections;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.DataSources;

/// <summary>
///     A list DataSource
/// </summary>
public class AnonymousTypeListDataSource : IDataSource
{
    private readonly int _dumpLevel;
    private readonly IEnumerable _listOfRows;

    /// <summary>
    ///     Converts a list of anonymous type items to an IEnumerable of Pdf Cells Data.
    /// </summary>
    /// <param name="listOfRows">list of items</param>
    /// <param name="dumpLevel">how many levels should be searched</param>
    public AnonymousTypeListDataSource(IEnumerable listOfRows, int dumpLevel = 2)
    {
        _listOfRows = listOfRows;
        _dumpLevel = dumpLevel;
    }

    // Public Methods (1) 

    /// <summary>
    ///     The data to render.
    /// </summary>
    /// <returns></returns>
    public IEnumerable<IList<CellData>> Rows()
    {
        if (_listOfRows is null)
        {
            yield break;
        }

        foreach (var item in _listOfRows)
        {
            yield return new DumpNestedProperties().DumpPropertyValues(item, parent: "", _dumpLevel);
        }
    }
}
