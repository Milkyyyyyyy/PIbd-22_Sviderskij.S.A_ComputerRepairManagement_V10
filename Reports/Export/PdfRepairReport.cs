using ComputerRepairManagement.Reports.Documents;
using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagement.Reports.Export
{
    public sealed class PdfRepairReport(
        ReportOutput output, IRepairOperationRepository operations, IRepairTypeRepository repairTypes)
    {
        public void Export(string path, DateTime date)
        {
            output.Save(path, "Работы по видам ремонта PDF", new { date = date.Date }, stream =>
            {
                var day = date.Date;
                var end = day == DateTime.MaxValue.Date ? DateTime.MaxValue : day.AddDays(1).AddTicks(-1);
                var names = repairTypes.GetAll().ToDictionary(type => type.Id, type => type.Name);
                var slices = operations.GetByPeriod(day, end)
                    .Where(operation => operation.PerformedAt.Date == day)
                    .GroupBy(operation => operation.RepairTypeId)
                    .Select(group => (Label: names.GetValueOrDefault(group.Key, $"Вид ремонта №{group.Key}"),
                        Count: group.Count()))
                    .OrderByDescending(slice => slice.Count)
                    .ThenBy(slice => slice.Label)
                    .ToArray();

                var report = new PdfBuilder();
                report.AddTitle("Распределение работ по видам ремонта");
                report.AddText($"Дата {date:dd.MM.yyyy} · Работ {slices.Sum(slice => slice.Count)}");
                if (slices.Length == 0)
                {
                    report.AddText("За выбранную дату ремонтных работ нет.");
                }
                else
                {
                    var chartSlices = slices.Length <= 8
                        ? slices
                        : slices.Take(7).Append((Label: "Прочие виды", Count: slices.Skip(7).Sum(slice => slice.Count)))
                            .ToArray();
                    report.AddPieChart(chartSlices
                        .Select(slice => (slice.Label.Length > 28 ? slice.Label[..25] + "…" : slice.Label, slice.Count))
                        .ToArray());
                    foreach (var slice in slices)
                    {
                        report.AddText($"{slice.Label} — {slice.Count}");
                    }
                }

                report.Save(stream);
            });
        }
    }
}
