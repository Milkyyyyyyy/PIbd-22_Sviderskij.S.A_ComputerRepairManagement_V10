using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ComputerRepairManagement.Reports.Documents
{
    internal sealed class WordBuilder
    {
        private readonly Body _body = new();

        public void AddTitle(string title) => _body.Append(Paragraph(title, bold: true, size: "30"));

        public void AddText(string text) => _body.Append(Paragraph(text));

        public void AddTable(
            IReadOnlyList<int> columnWidths, IReadOnlyList<string> headings, IEnumerable<IReadOnlyList<string>> rows)
        {
            if (headings.Count == 0 || columnWidths.Count != headings.Count || columnWidths.Any(width => width <= 0))
            {
                throw new ArgumentException("Для каждого столбца нужны заголовок и положительная ширина.");
            }

            var table = new Table(
                new TableProperties(
                    new TableWidth { Type = TableWidthUnitValues.Dxa, Width = FormatWidth(columnWidths.Sum()) },
                    new TableBorders(
                        new TopBorder { Val = BorderValues.Single, Size = 4 },
                        new LeftBorder { Val = BorderValues.Single, Size = 4 },
                        new BottomBorder { Val = BorderValues.Single, Size = 4 },
                        new RightBorder { Val = BorderValues.Single, Size = 4 },
                        new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                        new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }),
                    new TableLayout { Type = TableLayoutValues.Fixed }),
                new TableGrid(columnWidths.Select(width => new GridColumn { Width = FormatWidth(width) })));

            var tableRows = rows.Prepend(headings)
                .Select((values, rowIndex) =>
                {
                    if (values.Count != headings.Count)
                    {
                        throw new ArgumentException("Число ячеек строки должно совпадать с числом столбцов.");
                    }

                    return new TableRow(values.Select((value, columnIndex) =>
                        new TableCell(
                            new TableCellProperties(new TableCellWidth
                            {
                                Width = FormatWidth(columnWidths[columnIndex]),
                                Type = TableWidthUnitValues.Dxa
                            }),
                            Paragraph(value, bold: rowIndex == 0))));
                })
                .ToList();

            var header = tableRows.First();
            header.PrependChild(new TableRowProperties(new TableHeader()));
            table.Append(header);
            table.Append(tableRows.Skip(1));
            _body.Append(table);
        }

        public void Save(Stream destination)
        {
            using var document = WordprocessingDocument.Create(destination, WordprocessingDocumentType.Document);
            var main = document.AddMainDocumentPart();
            var body = (Body)_body.CloneNode(true);
            body.Append(new SectionProperties(
                new PageSize { Width = 16838, Height = 11906, Orient = PageOrientationValues.Landscape },
                new PageMargin { Left = 1100, Right = 1100, Top = 1100, Bottom = 1100 }));
            main.Document = new Document(body);
            main.Document.Save();
        }

        private static string FormatWidth(int width) => width.ToString(CultureInfo.InvariantCulture);

        private static Paragraph Paragraph(string text, bool bold = false, string size = "22")
        {
            var properties = new RunProperties(new RunFonts { Ascii = "Arial", HighAnsi = "Arial" });
            if (bold)
            {
                properties.Append(new Bold());
            }

            properties.Append(new FontSize { Val = size });
            var run = new Run(properties);
            var lines = text.ReplaceLineEndings("\n").Split('\n');
            run.Append(new Text(lines.First()) { Space = SpaceProcessingModeValues.Preserve });
            foreach (var line in lines.Skip(1))
            {
                run.Append(new Break(), new Text(line) { Space = SpaceProcessingModeValues.Preserve });
            }

            var paragraph = new Paragraph(run);
            if (size == "30")
            {
                paragraph.PrependChild(new ParagraphProperties(new KeepNext()));
            }

            return paragraph;
        }
    }
}
