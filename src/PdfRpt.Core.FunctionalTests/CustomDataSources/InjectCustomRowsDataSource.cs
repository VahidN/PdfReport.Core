using System.Collections;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public static class InjectCustomRowsDataSource
{
    public static IEnumerable MyTransactions()
    {
        var list = createTransactions();

        return list.Select(t => new
        {
            t.Id,
            t.Date,
            t.Description,
            Income = t.Type == TransactionType.Income ? t.SalePrice : 0,
            Payment = t.Type == TransactionType.Payment ? t.SalePrice : 0,
            Residue = t.Type == TransactionType.Income ? (int)t.SalePrice : (int)-t.SalePrice
        });
    }

    private static Transaction[] createTransactions()
        =>
        [
            new()
            {
                Id = 1,
                Date = DateTime.Now.AddDays(value: -10),
                Description = "Desc 1",
                SalePrice = 10,
                Type = TransactionType.Income
            },
            new()
            {
                Id = 2,
                Date = DateTime.Now.AddDays(value: -9),
                Description = "Desc 2",
                SalePrice = 2,
                Type = TransactionType.Payment
            },
            new()
            {
                Id = 3,
                Date = DateTime.Now.AddDays(value: -8),
                Description = "Desc 3",
                SalePrice = 5,
                Type = TransactionType.Payment
            },
            new()
            {
                Id = 4,
                Date = DateTime.Now.AddDays(value: -7),
                Description = "Desc 4",
                SalePrice = 7,
                Type = TransactionType.Income
            },
            new()
            {
                Id = 5,
                Date = DateTime.Now.AddDays(value: -5),
                Description = "Desc 5",
                SalePrice = 6,
                Type = TransactionType.Payment
            }
        ];
}
