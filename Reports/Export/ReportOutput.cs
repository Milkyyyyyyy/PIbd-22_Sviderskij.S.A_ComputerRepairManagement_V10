using Serilog;

namespace ComputerRepairManagement.Reports.Export
{
    public sealed class ReportOutput(ILogger logger)
    {
        internal void Save(string path, string report, object parameters, Action<Stream> write)
        {
            logger.Information("Формирование отчёта {Report}, параметры: {@Parameters}, файл: {Path}",
                report, parameters, path);
            try
            {
                var destination = Path.GetFullPath(path);
                var folder = Path.GetDirectoryName(destination)!;
                var temporaryFile = Path.Combine(folder, $".crm-report-{Guid.NewGuid():N}.tmp");
                try
                {
                    using (var stream = new FileStream(temporaryFile, FileMode.CreateNew, FileAccess.ReadWrite))
                    {
                        write(stream);
                    }

                    File.Move(temporaryFile, destination, overwrite: true);
                }
                finally
                {
                    File.Delete(temporaryFile);
                }

                logger.Information("Отчёт {Report} сформирован, файл: {Path}", report, destination);
            }
            catch (Exception exception)
            {
                logger.Error(exception, "Ошибка формирования отчёта {Report}, параметры: {@Parameters}, файл: {Path}",
                    report, parameters, path);
                throw;
            }
        }
    }
}
