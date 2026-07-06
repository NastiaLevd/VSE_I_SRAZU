using System.Diagnostics;

namespace SportManager;

internal interface IReportExporter
{
    void ExportWord(System.Data.DataTable table, string title, string path);
    void ExportExcel(System.Data.DataTable table, string title, string path);
}

internal sealed class ReportExporter : IReportExporter
{
    public void ExportWord(System.Data.DataTable table, string title, string path) =>
        OfficeReportExporter.ExportWord(table, title, path);

    public void ExportExcel(System.Data.DataTable table, string title, string path) =>
        OfficeReportExporter.ExportExcel(table, title, path);
}

internal interface IApplicationService
{
    void BackupDatabase(string sourcePath, string destinationPath);
    void OpenDatabaseLocation(string databasePath);
    void OpenFile(string path);
}

internal sealed class WindowsApplicationService : IApplicationService
{
    public void BackupDatabase(string sourcePath, string destinationPath) =>
        File.Copy(sourcePath, destinationPath, true);

    public void OpenDatabaseLocation(string databasePath) =>
        Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{databasePath}\"")
        {
            UseShellExecute = true
        });

    public void OpenFile(string path) =>
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
}
