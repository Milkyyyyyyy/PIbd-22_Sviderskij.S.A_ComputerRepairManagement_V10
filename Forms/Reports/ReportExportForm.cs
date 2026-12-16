namespace ComputerRepairManagement.Forms.Reports
{
    public abstract class ReportExportForm(string title) : BaseEditForm(title)
    {
        protected bool SaveReport(string fileName, string extension, string format, Action<string> export)
        {
            using var dialog = new SaveFileDialog
            {
                Title = Text,
                FileName = fileName,
                DefaultExt = extension,
                AddExtension = true,
                Filter = $"{format} (*.{extension})|*.{extension}",
                OverwritePrompt = true,
                RestoreDirectory = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return false;
            }

            if (!Path.GetExtension(dialog.FileName).Equals("." + extension, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Укажите расширение .{extension} для этого отчёта.");
            }

            export(dialog.FileName);
            return true;
        }
    }
}
