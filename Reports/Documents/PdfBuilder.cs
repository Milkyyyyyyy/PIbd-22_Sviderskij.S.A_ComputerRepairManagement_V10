using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using Color = MigraDoc.DocumentObjectModel.Color;

namespace ComputerRepairManagement.Reports.Documents
{
    internal sealed class PdfBuilder
    {
        private static readonly Color[] SliceColors =
        [
            Color.FromRgb(43, 103, 160), Color.FromRgb(223, 128, 43), Color.FromRgb(71, 137, 92),
            Color.FromRgb(155, 93, 148), Color.FromRgb(198, 161, 56), Color.FromRgb(69, 147, 153),
            Color.FromRgb(180, 80, 86), Color.FromRgb(123, 130, 142)
        ];

        private readonly Document _document = new();
        private readonly Section _section;

        public PdfBuilder()
        {
            var normal = _document.Styles[StyleNames.Normal]!;
            normal.Font.Name = "Arial";
            normal.Font.Size = Unit.FromPoint(11);
            normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(5);
            _section = _document.AddSection();
            _section.PageSetup.PageFormat = PageFormat.A4;
            _section.PageSetup.LeftMargin = Unit.FromCentimeter(2);
            _section.PageSetup.RightMargin = Unit.FromCentimeter(2);
        }

        public void AddTitle(string text)
        {
            var title = _section.AddParagraph(text);
            title.Format.Font.Bold = true;
            title.Format.Font.Size = Unit.FromPoint(18);
            title.Format.SpaceAfter = Unit.FromPoint(10);
            title.Format.KeepWithNext = true;
        }

        public void AddText(string text) => _section.AddParagraph(text);

        public void AddPieChart(IReadOnlyList<(string Label, int Count)> slices)
        {
            if (slices.Count == 0 || slices.Any(slice => slice.Count <= 0))
            {
                throw new ArgumentException("Для круговой диаграммы нужны положительные значения.");
            }

            var chart = _section.AddChart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(17);
            chart.Height = Unit.FromCentimeter(10);
            chart.Format.Font.Name = "Arial";
            chart.Format.Font.Size = Unit.FromPoint(10);
            chart.PlotArea.LeftPadding = Unit.FromCentimeter(0.35);
            chart.PlotArea.RightPadding = Unit.FromCentimeter(0.35);
            var series = chart.SeriesCollection.AddSeries();
            for (var index = 0; index < slices.Count; index++)
            {
                var point = series.Add(slices[index].Count);
                point.FillFormat.Color = SliceColors[index % SliceColors.Length];
            }

            chart.XValues.AddXSeries().Add(slices.Select(slice => slice.Label).ToArray());
            chart.RightArea.AddLegend().Format.Font.Name = "Arial";
        }

        public void Save(Stream destination)
        {
            var renderer = new PdfDocumentRenderer { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(destination, closeStream: false);
        }
    }
}
