using System.Drawing;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.FluentInterface;
using PdfRpt.Core.FunctionalTests.Models;

namespace PdfRpt.Core.FunctionalTests.PdfReports;

[TestClass]
public class AcroFormTemplatePdfReport
{
    [TestMethod]
    public void Verify_AcroFormTemplatePdfReport_Can_Be_Created()
    {
        var report = CreateAcroFormTemplatePdfReport();

        TestUtils.VerifyPdfFileIsReadable(report.FileName ??
                                          throw new InvalidOperationException(message: "FileName is not set"));
    }

    public IPdfReportData CreateAcroFormTemplatePdfReport()
        => new PdfReport().DocumentPreferences(doc =>
            {
                doc.RunDirection(PdfRunDirection.LeftToRight);
                doc.Orientation(PageOrientation.Portrait);
                doc.PageSize(PdfPageSize.A4);

                doc.DocumentMetadata(new DocumentMetadata
                {
                    Author = "Vahid",
                    Application = "PdfRpt",
                    Keywords = "Test",
                    Subject = "Test Rpt",
                    Title = "Test"
                });

                doc.Compression(new CompressionSettings
                {
                    EnableCompression = true,
                    EnableFullCompression = true
                });
            })
            .DefaultFonts(fonts =>
            {
                fonts.Path(TestUtils.GetTahomaFontPath(), TestUtils.GetVerdanaFontPath());
                fonts.Size(value: 9);
                fonts.Color(Color.Black);
            })
            .PagesFooter(footer =>
            {
                footer.DefaultFooter(DateTime.Now.ToString(format: "MM/dd/yyyy", CultureInfo.InvariantCulture));
            })
            .PagesHeader(header =>
            {
                header.CacheHeader(cache: true); // It's a default setting to improve the performance.

                header.DefaultHeader(defaultHeader =>
                {
                    defaultHeader.RunDirection(PdfRunDirection.LeftToRight);
                    defaultHeader.ImagePath(TestUtils.GetImagePath(fileName: "01.png"));
                    defaultHeader.Message(value: "Our new rpt.");
                });
            })
            .MainTableTemplate(template =>
            {
                template.BasicTemplate(BasicTemplate.SilverTemplate);
            })
            .MainTablePreferences(table =>
            {
                table.ColumnsWidthsType(TableColumnWidthType.Relative);
            })
            .MainTableDataSource(dataSource =>
            {
                var listOfRows = new List<AcroFormModel>();

                for (var i = 1; i <= 20; i++)
                {
                    listOfRows.Add(new AcroFormModel
                    {
                        Id = i,
                        Age = 20 + i,
                        Name = string.Create(CultureInfo.InvariantCulture, $"N{i}"),
                        LastName = string.Create(CultureInfo.InvariantCulture, $"L{i}"),
                        Gender = i % 2 == 0 ? "Male" : "Female"
                    });
                }

                dataSource.StronglyTypedList(listOfRows);
            })
            .MainTableEvents(events =>
            {
                events.DataSourceIsEmpty(message: "There is no data available to display.");
            })
            .MainTableColumns(columns =>
            {
                columns.AddColumn(column =>
                {
                    column.PropertyName(name: "rowNo");
                    column.IsRowNumber(rowNumber: true);
                    column.Width(value: 1);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 0);
                    column.HeaderCell(caption: "#");
                });

                columns.AddColumn(column =>
                {
                    column.PropertyName<AcroFormModel>(x => x.Id);
                    column.HeaderCell(caption: "AcroForm");
                    column.Width(value: 6);
                    column.CellsHorizontalAlignment(HorizontalAlignment.Center);
                    column.IsVisible(visible: true);
                    column.Order(value: 1);

                    column.ColumnItemsTemplate(template =>
                    {
                        template.PdfTemplate(
                            Path.Combine(TestUtils.GetBaseDir(), path2: "data", path3: "AcroFormSample.pdf"),
                            (data, form, _) =>
                            {
                                form.GenerateAppearances = true;

                                foreach (var item in data)
                                {
                                    var value = item.PropertyValue is null ? "" : Invariant($"{item.PropertyValue}");

                                    if (item.PropertyNameEquals<AcroFormModel>(x => x.Gender))
                                    {
                                        if (value == "Male")
                                        {
                                            form.SetField(name: "Male",
                                                value: ""); // "" and "Off" are valid values here
                                        }

                                        if (value == "Female")
                                        {
                                            form.SetField(name: "Female", value: "");
                                        }
                                    }
                                    else
                                    {
                                        form.SetField(item.PropertyName, value);
                                    }
                                }
                            });
                    });
                });
            })
            .Generate(data => data.AsPdfFile(TestUtils.GetOutputFileName()));
}
