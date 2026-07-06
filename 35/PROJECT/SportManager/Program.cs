namespace SportManager;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        var selfTest = args.Contains("--self-test", StringComparer.OrdinalIgnoreCase);
        var officeTest = args.Contains("--office-test", StringComparer.OrdinalIgnoreCase);
        var sportsPreview = args.Contains("--preview-sports", StringComparer.OrdinalIgnoreCase);
        var reportsPreview = args.Contains("--preview-reports", StringComparer.OrdinalIgnoreCase);

        ISportRepository repository = new SportRepository();
        IReportExporter reportExporter = new ReportExporter();
        IApplicationService applicationService = new WindowsApplicationService();
        IViewFactory viewFactory = new WinFormsViewFactory();

        try
        {
            if (officeTest)
            {
                RunOfficeTest(repository, reportExporter);
                return;
            }

            if (selfTest)
            {
                RunSelfTest(repository);
                return;
            }

            repository.Initialize();
            var applicationController = new ApplicationController(
                repository,
                reportExporter,
                applicationService,
                viewFactory);
            if (sportsPreview)
            {
                applicationController.RunTablePreview(TableDefinitions.Sports);
                return;
            }

            if (reportsPreview)
            {
                applicationController.RunReportsPreview();
                return;
            }

            applicationController.RunMain();
        }
        catch (Exception exception)
        {
            if (selfTest || officeTest)
            {
                Environment.ExitCode = 1;
            }
            MessageBox.Show(
                $"Приложение не удалось запустить.\n\n{exception.Message}\n\n" +
                "Проверьте, что установлен Microsoft Access Database Engine (64-bit).",
                "Спортивная база данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static void RunOfficeTest(ISportRepository repository, IReportExporter exporter)
    {
        repository.Initialize();
        var query = QueryDefinitions.All.Single(definition => definition.Name == "Запрос_ДляОтчета");
        var result = repository.RunQuery(query);
        var directory = Path.Combine(Path.GetTempPath(), $"sport_office_{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        var wordPath = Path.Combine(directory, "report.docx");
        var excelPath = Path.Combine(directory, "report.xlsx");
        try
        {
            exporter.ExportWord(result, "Проверка отчета", wordPath);
            exporter.ExportExcel(result, "Проверка отчета", excelPath);
            if (!File.Exists(wordPath) || !File.Exists(excelPath))
            {
                throw new InvalidOperationException("Office report self-test failed.");
            }
            Console.WriteLine($"WORD: {new FileInfo(wordPath).Length} bytes");
            Console.WriteLine($"EXCEL: {new FileInfo(excelPath).Length} bytes");
            Console.WriteLine("OFFICE REPORTS: OK");
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    private static void RunSelfTest(ISportRepository repository)
    {
        var template = Path.Combine(AppContext.BaseDirectory, "Data", "sport_access_project.accdb");
        var temporary = Path.Combine(Path.GetTempPath(), $"sport_selftest_{Guid.NewGuid():N}.accdb");
        File.Copy(template, temporary);
        try
        {
            repository.Initialize(temporary);
            foreach (var table in TableDefinitions.All)
            {
                Console.WriteLine($"TABLE {table.TableName}: {repository.Count(table)}");
            }

            foreach (var query in QueryDefinitions.All.Where(query => query.Kind == QueryKind.Select))
            {
                Console.WriteLine($"QUERY {query.Name}: {repository.RunQuery(query).Rows.Count}");
            }

            var parameterQuery = QueryDefinitions.All.Single(query => query.Kind == QueryKind.Surname);
            var parameterRows = repository.RunQuery(parameterQuery, "Караваев").Rows.Count;
            Console.WriteLine($"QUERY {parameterQuery.Name}: {parameterRows}");
            if (parameterRows == 0)
            {
                throw new InvalidOperationException("Parameterized query self-test failed.");
            }

            var updateQuery = QueryDefinitions.All.Single(query => query.Kind == QueryKind.UpdateRank);
            var deleteQuery = QueryDefinitions.All.Single(query => query.Kind == QueryKind.DeleteOld);
            _ = repository.RunAction(updateQuery, "НесуществующаяФамилия", "Самопроверка");
            _ = repository.RunAction(deleteQuery);
            Console.WriteLine("ACTION QUERIES: OK");

            var before = repository.Count(TableDefinitions.Sports);
            var insertedId = repository.SaveRecord(
                TableDefinitions.Sports,
                null,
                new Dictionary<string, object?>
                {
                    ["НазваниеВида"] = "Самопроверка",
                    ["ЕдиницаИзмерения"] = "ед.",
                    ["МировойРекорд"] = null,
                    ["ДатаРекорда"] = null,
                    ["ЛучшийМеньше"] = false
                });
            repository.DeleteRecord(TableDefinitions.Sports, insertedId);
            if (repository.Count(TableDefinitions.Sports) != before)
            {
                throw new InvalidOperationException("CRUD self-test failed.");
            }
            Console.WriteLine("CRUD: OK");
            Console.WriteLine("SELF-TEST: OK");
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
