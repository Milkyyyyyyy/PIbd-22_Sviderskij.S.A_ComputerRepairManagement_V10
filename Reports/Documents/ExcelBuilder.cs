using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace ComputerRepairManagement.Reports.Documents
{
    internal sealed class ExcelBuilder
    {
        private const uint TitleStyle = 1;
        private const uint HeaderStyle = 2;
        private const uint TextStyle = 3;
        private const uint NumberStyle = 4;
        private const uint DateStyle = 5;
        private const uint TotalStyle = 6;
        private const uint TotalNumberStyle = 7;
        private const uint DateFormatId = 164;

        private readonly SheetData _sheetData = new();
        private readonly List<double> _columnWidths = [];

        public void AddTitle(string title) => AppendRow([title], _ => TitleStyle);

        public void AddText(string text) => AppendRow([text], _ => 0);

        public void AddTable(
            IReadOnlyList<string> headings, IReadOnlyList<double> widths,
            IEnumerable<IReadOnlyList<object?>> rows, IReadOnlyList<object?> totals)
        {
            if (widths.Count != headings.Count || headings.Count is < 1 or > 16384 ||
                widths.Any(width => !double.IsFinite(width) || width <= 0 || width > 255))
            {
                throw new ArgumentException("Укажите допустимую ширину для каждого столбца.");
            }

            var tableRows = rows.ToList();
            if (tableRows.Append(totals).Any(row => row.Count != headings.Count))
            {
                throw new ArgumentException("Число ячеек строки должно совпадать с числом столбцов.");
            }

            _columnWidths.Clear();
            _columnWidths.AddRange(widths);
            AppendRow(headings, _ => HeaderStyle);
            foreach (var row in tableRows)
            {
                AppendRow(row, value => value switch
                {
                    DateTime => DateStyle,
                    int or long or decimal => NumberStyle,
                    _ => TextStyle
                });
            }

            AppendRow(totals, value => value is int or long or decimal ? TotalNumberStyle : TotalStyle);
        }

        public void Save(Stream destination, string sheetName)
        {
            using var document = SpreadsheetDocument.Create(destination, SpreadsheetDocumentType.Workbook);
            var workbookPart = document.AddWorkbookPart();
            var styles = workbookPart.AddNewPart<WorkbookStylesPart>();
            styles.Stylesheet = CreateStyles();

            var worksheet = workbookPart.AddNewPart<WorksheetPart>();
            worksheet.Worksheet = new Worksheet();
            if (_columnWidths.Count > 0)
            {
                worksheet.Worksheet.Append(new Columns(_columnWidths.Select((width, index) =>
                    new Column { Min = (uint)index + 1, Max = (uint)index + 1, Width = width, CustomWidth = true })));
            }

            worksheet.Worksheet.Append(_sheetData.CloneNode(true));
            workbookPart.Workbook = new Workbook(new Sheets(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheet),
                SheetId = 1,
                Name = sheetName
            }));
        }

        private void AppendRow(IReadOnlyList<object?> values, Func<object?, uint> style)
        {
            var number = (uint)_sheetData.ChildElements.Count + 1;
            var row = new Row { RowIndex = number };
            row.Append(values.Select((value, index) =>
                CreateCell(value, style(value), ColumnName(index + 1) + number.ToString(CultureInfo.InvariantCulture))));
            _sheetData.Append(row);
        }

        private static Cell CreateCell(object? value, uint style, string reference)
        {
            var cell = new Cell { CellReference = reference, StyleIndex = style };
            switch (value)
            {
                case null:
                    break;
                case DateTime date:
                    cell.DataType = CellValues.Number;
                    cell.CellValue = new CellValue(date.ToOADate().ToString("R", CultureInfo.InvariantCulture));
                    break;
                case int or long or decimal:
                    cell.DataType = CellValues.Number;
                    cell.CellValue = new CellValue(Convert.ToString(value, CultureInfo.InvariantCulture)!);
                    break;
                default:
                    cell.DataType = CellValues.InlineString;
                    cell.InlineString = new InlineString(
                        new Text(value.ToString()!) { Space = SpaceProcessingModeValues.Preserve });
                    break;
            }

            return cell;
        }

        private static string ColumnName(int index)
        {
            var result = string.Empty;
            while (index > 0)
            {
                index--;
                result = (char)('A' + index % 26) + result;
                index /= 26;
            }

            return result;
        }

        private static Stylesheet CreateStyles() => new(
            new NumberingFormats(new NumberingFormat { NumberFormatId = DateFormatId, FormatCode = "dd.mm.yyyy hh:mm" }),
            new Fonts(
                new Font(new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
                new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
                new Font(new Bold(), new FontSize { Val = 15 }, new FontName { Val = "Arial" })),
            new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                new Fill(new PatternFill(new ForegroundColor { Rgb = "FFDCE8F5" }) { PatternType = PatternValues.Solid })),
            new Borders(new Border(), new Border(
                new LeftBorder { Style = BorderStyleValues.Thin },
                new RightBorder { Style = BorderStyleValues.Thin },
                new TopBorder { Style = BorderStyleValues.Thin },
                new BottomBorder { Style = BorderStyleValues.Thin })),
            new CellStyleFormats(new CellFormat()),
            new CellFormats(
                new CellFormat(),
                Format(font: 2),
                Format(HorizontalAlignmentValues.Center, font: 1, border: 1, fill: 2),
                Format(HorizontalAlignmentValues.Left, border: 1),
                Format(HorizontalAlignmentValues.Right, border: 1),
                Format(HorizontalAlignmentValues.Center, border: 1, numberFormat: DateFormatId),
                Format(HorizontalAlignmentValues.Left, font: 1, border: 1, fill: 2, wrap: true),
                Format(HorizontalAlignmentValues.Right, font: 1, border: 1, fill: 2)),
            new CellStyles(new CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }));

        private static CellFormat Format(HorizontalAlignmentValues? align = null,
            uint font = 0, uint border = 0, uint fill = 0, uint numberFormat = 0, bool wrap = false)
        {
            var format = new CellFormat
            {
                FormatId = 0,
                FontId = font,
                BorderId = border,
                FillId = fill,
                NumberFormatId = numberFormat,
                ApplyFont = font != 0,
                ApplyBorder = border != 0,
                ApplyFill = fill != 0,
                ApplyNumberFormat = numberFormat != 0
            };
            if (align.HasValue)
            {
                format.ApplyAlignment = true;
                format.Alignment = new Alignment
                {
                    Horizontal = align.Value,
                    Vertical = VerticalAlignmentValues.Center,
                    WrapText = wrap
                };
            }

            return format;
        }
    }
}
