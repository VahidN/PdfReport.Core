using System.Collections;
using PdfRpt.Core.DataSources;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.CustomDataSources;

public static class DataGenerator
{
    public static IEnumerable ContactsList()
        => createContacts()
            .flattenContacts()
            .Pivot(x => new
            {
                x.Id,
                x.FirstName,
                x.LastName
            }, x1 => x1.PhoneType, persons => $"({persons.First().AreaCode}) {persons.First().PhoneNumber}", x3 => new
            {
                Count = x3.Count()
            });

    private static IEnumerable<FlatContact> flattenContacts(this IList<Person> source)
    {
        foreach (var person in source)
        {
            foreach (var phone in person.Phones)
            {
                yield return new FlatContact
                {
                    Id = person.Id,
                    FirstName = person.Name,
                    LastName = person.LastName,
                    PhoneType = phone.PhoneType,
                    PhoneNumber = phone.PhoneNumber,
                    AreaCode = phone.AreaCode
                };
            }
        }
    }

    private static List<Person> createContacts()
        =>
        [
            new()
            {
                Id = 1,
                Name = "John",
                LastName = "Doe",
                Phones = new List<Phone>
                {
                    new(PhoneType.Home, areaCode: "305", phoneNumber: "555-1111"),
                    new(PhoneType.Office, areaCode: "305", phoneNumber: "555-2222"),
                    new(PhoneType.Cell, areaCode: "305", phoneNumber: "555-3333")
                }
            },
            new()
            {
                Id = 2,
                Name = "Jane",
                LastName = "Doe",
                Phones = new List<Phone>
                {
                    new(PhoneType.Home, areaCode: "305", phoneNumber: "555-1111"),
                    new(PhoneType.Office, areaCode: "305", phoneNumber: "555-4444"),
                    new(PhoneType.Cell, areaCode: "305", phoneNumber: "555-5555")
                }
            },
            new()
            {
                Id = 3,
                Name = "Jerome",
                LastName = "Doe",
                Phones = new List<Phone>
                {
                    new(PhoneType.Home, areaCode: "305", phoneNumber: "555-6666"),
                    new(PhoneType.Office, areaCode: "305", phoneNumber: "555-2222"),
                    new(PhoneType.Cell, areaCode: "305", phoneNumber: "555-7777")
                }
            },
            new()
            {
                Id = 4,
                Name = "Joel",
                LastName = "Smith",
                Phones = new List<Phone>
                {
                    new(PhoneType.Fax, areaCode: "305", phoneNumber: "555-6666"),
                    new(PhoneType.Cell, areaCode: "305", phoneNumber: "555-7777")
                }
            }
        ];
}
