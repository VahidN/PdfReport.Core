using System.Collections;
using PdfRpt.Core.DataSources;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public static class TransactionsDataSource
{
    public static IEnumerable PivotTransactionsList()
        => createTransactionsList()
            .Pivot(x => new
                {
                    x.SalesPerson
                }, x1 => $"{x1.Product} SalePrice", x2 => x2.Sum(x4 => x4.SalePrice), x8 => $"{x8.Product} Count",
                x7 => x7.Count(), x3 => new
                {
                    Count = x3.Count<Transaction>(),
                    SalePrice = x3.Sum(x6 => x6.SalePrice)
                });

    private static List<Transaction> createTransactionsList()
        => new()
        {
            new Transaction(new DateTime(year: 2011, month: 11, day: 28), salesPerson: "Chris", product: "Corolla",
                salePrice: 4000F),
            new Transaction(new DateTime(year: 2011, month: 11, day: 29), salesPerson: "Brian", product: "Prius",
                salePrice: 2000F),
            new Transaction(new DateTime(year: 2011, month: 11, day: 30), salesPerson: "Chris", product: "Camry",
                salePrice: 5000F),
            new Transaction(new DateTime(year: 2011, month: 11, day: 30), salesPerson: "Jason", product: "Corolla",
                salePrice: 1000F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 1), salesPerson: "Brian", product: "Camry",
                salePrice: 4000F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 1), salesPerson: "Chris", product: "Camry",
                salePrice: 2000F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 2), salesPerson: "Chris", product: "Corolla",
                salePrice: 2500F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 3), salesPerson: "Jason", product: "Camry",
                salePrice: 1100F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 4), salesPerson: "Brian", product: "Corolla",
                salePrice: 1200F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 4), salesPerson: "Jason", product: "Prius",
                salePrice: 1700F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 5), salesPerson: "Brian", product: "Corolla",
                salePrice: 900F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 6), salesPerson: "Jason", product: "Prius",
                salePrice: 1300F),
            new Transaction(new DateTime(year: 2011, month: 12, day: 7), salesPerson: "Chris", product: "Prius",
                salePrice: 2000F)
        };
}
