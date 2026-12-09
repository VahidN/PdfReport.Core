#pragma warning disable CA1814
using PdfRpt.Core.Contracts;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public class BiDimensionalArrayDataSource(
    string[,] inputTable) : IDataSource
{
    private readonly string[,] _inputTable = inputTable;

    public IEnumerable<IList<CellData>> Rows()
    {
        for (var i = 0; i < _inputTable.GetLength(dimension: 0); i++)
        {
            var result = new List<CellData>();

            for (var j = 0; j < _inputTable.GetLength(dimension: 1); j++)
            {
                var pdfCellData = new CellData
                {
                    PropertyName = string.Create(CultureInfo.InvariantCulture, $"Col{j}"),
                    PropertyValue = _inputTable[i, j],
                    PropertyIndex = j
                };

                result.Add(pdfCellData);
            }

            yield return result;
        }
    }
}
#pragma warning restore CA1814
