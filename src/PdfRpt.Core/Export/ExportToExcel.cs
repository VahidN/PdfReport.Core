using PdfRpt.Core.Aggregates.Numbers;
using PdfRpt.Core.ColumnsItemsTemplates;
using PdfRpt.Core.Contracts;
using PdfRpt.Core.Helper;
#if NET40
using PdfRpt.Core.Core.Helper;
#endif

namespace PdfRpt.Core.Export;

/// <summary>
///     Microsoft Excel Worksheet DataExporter (Streaming, Zero-Dependency Native OpenXML)
/// </summary>
public sealed class ExportToExcel : IDataExporter, IDisposable
{
    private readonly Dictionary<Type, string> _rowFunctions = new()
    {
        {
            typeof(Average), "average"
        },
        {
            typeof(Maximum), "max"
        },
        {
            typeof(Minimum), "min"
        },
        {
            typeof(StdDev), "stdDev"
        },
        {
            typeof(Sum), "sum"
        },
        {
            typeof(Variance), "var"
        }
    };

    private readonly Dictionary<int, string> _uniqueHeaders = new();
    private int _col = 1;
    private IList<ColumnAttributes> _columns = [];

    private bool _disposed;
    private int _outlineLevel = -1;
    private int _row = 1;
    private StreamingXlsxWriter? _writer;

    public required string DateTimeFormat { get; set; }

    public string? Footer { get; set; }

    public string? Header { get; set; }

    public required string Numberformat { get; set; }

    public bool PageLayoutView { get; set; }

    public bool ShowGridLines { get; set; }

    public TableStyles TableStyle { get; set; } = TableStyles.Medium2;

    public required string TimeSpanFormat { get; set; }

    public required string WorksheetName { get; set; }

    public string? Description { get; set; }

    public string? FileName { get; set; }

    public byte[] ClosingDocument()
    {
        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null.");
        }

        configureTableAggregates();
        var result = _writer.FinishAndGetBytes(_row - 1, _columns.Count);
        Dispose();

        return result;
    }

    public void DocumentOpened(IList<ColumnAttributes> pdfColumnsAttributes, DocumentPreferences documentPreferences)
    {
        _columns = pdfColumnsAttributes ?? throw new ArgumentNullException(nameof(pdfColumnsAttributes));

        if (string.IsNullOrEmpty(WorksheetName))
        {
            throw new InvalidOperationException(message: "Please set the WorksheetName.");
        }

        initFormats();

        _writer?.Dispose();

        _writer = new StreamingXlsxWriter
        {
            WorksheetName = WorksheetName,
            NumberFormat = Numberformat,
            DateTimeFormat = DateTimeFormat,
            TimeSpanFormat = TimeSpanFormat,
            ShowGridLines = ShowGridLines,
            PageLayoutView = PageLayoutView,
            HeaderText = Header,
            FooterText = Footer,
            TableStyleName = TableStyle == TableStyles.None ? null : $"TableStyle{TableStyle}",
            IsRightToLeft = documentPreferences?.PagePreferences?.RunDirection == PdfRunDirection.RightToLeft,
            IsPortrait = documentPreferences?.PagePreferences?.Orientation == PageOrientation.Portrait,
            Title = documentPreferences?.DocumentMetadata?.Title,
            Author = documentPreferences?.DocumentMetadata?.Author,
            Subject = documentPreferences?.DocumentMetadata?.Subject,
            Keywords = documentPreferences?.DocumentMetadata?.Keywords
        };

        _writer.BeginDocument();
        printHeader();
    }

    public void RowAdded(IList<CellData> cellsData, bool isNewGroupStarted)
    {
        if (cellsData is null)
        {
            throw new ArgumentNullException(nameof(cellsData));
        }

        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null.");
        }

        _col = 1;
        var outlineLevel = getRowOutlineLevel(isNewGroupStarted);
        _writer.BeginRow(_row, outlineLevel);

        foreach (var item in cellsData)
        {
            var alignment = getHorizontalAlignment(_col - 1);
            var itemType = item.PropertyValue?.GetType() ?? typeof(string);

            if (isByteArrayImageField(item))
            {
                _writer.AddImage(_row, _col, (byte[]?)item.PropertyValue);
            }
            else if (isImageFilePathField(item))
            {
                var filePath = item.PropertyValue.ToSafeString();

                if (File.Exists(filePath))
                {
                    _writer.AddImage(_row, _col, File.ReadAllBytes(filePath));
                }
            }
            else if (itemType.IsNumericType())
            {
                var numericVal = Convert.ToDouble(item.PropertyValue, CultureInfo.InvariantCulture);

                _writer.WriteNumericCell(_row, _col, numericVal,
                    alignment);
            }
            else if (!string.IsNullOrEmpty(item.FormattedValue))
            {
                _writer.WriteStringCell(_row, _col, item.FormattedValue.ToSafeString(),
                    alignment);
            }
            else if (itemType == typeof(DateTime))
            {
                _writer.WriteDateTimeCell(_row, _col, (DateTime?)item.PropertyValue,
                    alignment);
            }
            else if (itemType == typeof(TimeSpan))
            {
                _writer.WriteTimeSpanCell(_row, _col, (TimeSpan?)item.PropertyValue,
                    alignment);
            }
            else
            {
                var strVal = item.PropertyValue?.ToSafeString() ?? "";

                _writer.WriteStringCell(_row, _col, strVal,
                    alignment);
            }

            _col++;
        }

        _writer.EndRow(_row);
        _row++;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _writer?.Dispose();
        _writer = null;

        _disposed = true;
    }

    private void initFormats()
    {
        if (string.IsNullOrEmpty(Numberformat))
        {
            Numberformat = "#,##0";
        }

        if (string.IsNullOrEmpty(DateTimeFormat))
        {
            DateTimeFormat = "yyyy-MM-dd hh:mm";
        }

        if (string.IsNullOrEmpty(TimeSpanFormat))
        {
            TimeSpanFormat = "hh:mm:ss";
        }
    }

    private string getHorizontalAlignment(int idx)
    {
        var align = _columns[idx].CellsHorizontalAlignment ?? HorizontalAlignment.Center;

        return align switch
        {
            HorizontalAlignment.Left => "left",
            HorizontalAlignment.Right => "right",
            HorizontalAlignment.Justified or HorizontalAlignment.JustifiedAll => "justify",
            _ => "center"
        };
    }

    private bool isByteArrayImageField(CellData item)
        => item.PropertyValue is byte[] && _columns[_col - 1].ColumnItemsTemplate is ByteArrayImageField;

    private bool isImageFilePathField(CellData item)
        => item.PropertyValue is not null && _columns[_col - 1].ColumnItemsTemplate is ImageFilePathField;

    private void printHeader()
    {
        var duplicates = _columns.GroupBy(x => x.HeaderCell!.Caption)
            .Where(g => g.Skip(count: 1).Any())
            .Select(g => g.Key)
            .ToList();

        var counterDictionary = new Dictionary<string, int>();

        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null.");
        }

        _writer.BeginRow(_row, outlineLevel: null);

        foreach (var item in _columns)
        {
            var caption = item.HeaderCell?.Caption?.Replace(oldValue: "[", newValue: "(", StringComparison.Ordinal)
                .Replace(oldValue: "]", newValue: ")", StringComparison.Ordinal)
                .Trim() ?? "";

            if (duplicates.Contains(caption))
            {
                if (counterDictionary.TryGetValue(caption, out var value))
                {
                    counterDictionary[caption] = ++value;
                }
                else
                {
                    counterDictionary.Add(caption, value: 1);
                }

                caption = string.Format(CultureInfo.InvariantCulture, format: "{0} ({1})", caption,
                    counterDictionary[caption]);
            }

            var align = getHorizontalAlignment(_col - 1);

            _writer.WriteHeaderCell(_row, _col, caption,
                align);

            _uniqueHeaders.Add(_col, caption);
            _col++;
        }

        _writer.EndRow(_row);
        _row++;
    }

    private int? getRowOutlineLevel(bool isNewGroupStarted)
    {
        if (isNewGroupStarted)
        {
            _outlineLevel = 1;

            return 0;
        }

        if (_outlineLevel != -1)
        {
            return _outlineLevel;
        }

        return null;
    }

    private void configureTableAggregates()
    {
        if (_writer is null)
        {
            throw new InvalidOperationException(message: "_writer is null.");
        }

        for (var i = 0; i < _columns.Count; i++)
        {
            var colAttr = _columns[i];
            var colIdx = i + 1;
            string? funcName = null;

            if (colAttr.AggregateFunction is not null)
            {
                var function = colAttr.AggregateFunction;

                if (function is AggregateProvider aggregateProvider)
                {
                    function = aggregateProvider.ColumnAggregateFunction;
                }

                _rowFunctions.TryGetValue(function.GetType(), out funcName);
            }

            _writer.RegisterTableColumn(colIdx, _uniqueHeaders[colIdx], funcName);
        }
    }
}
