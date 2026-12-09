using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;

namespace PdfRpt.Core.DataSources;

/// <summary>
///     A list DataSource
/// </summary>
/// <typeparam name="T">Type of the list's items</typeparam>
public class StronglyTypedListDataSource<T> : IDataSource
    where T : class
{
    private readonly int _dumpLevel;
    private readonly IEnumerable<T> _listOfRows;

    /// <summary>
    ///     Converts a list of strongly typed items to an IEnumerable of Pdf Cells Data.
    ///     It's useful for working with different ORM's, because final results of all them could be
    ///     a strongly typed list of data.
    /// </summary>
    /// <param name="listOfRows">list of items</param>
    /// <param name="dumpLevel">how many levels should be searched</param>
    public StronglyTypedListDataSource(IEnumerable<T> listOfRows, int dumpLevel = 2)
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
