namespace SportManager;

internal interface IApplicationNavigator
{
    void OpenTable(TableDefinition definition);
    void OpenReports();
}

internal sealed class MainController
{
    private readonly IMainView _view;
    private readonly ISportRepository _repository;
    private readonly IApplicationService _applicationService;
    private readonly IApplicationNavigator _navigator;

    public MainController(
        IMainView view,
        ISportRepository repository,
        IApplicationService applicationService,
        IApplicationNavigator navigator)
    {
        _view = view;
        _repository = repository;
        _applicationService = applicationService;
        _navigator = navigator;

        view.ViewReady += (_, _) => RefreshDashboard();
        view.ViewActivated += (_, _) => RefreshDashboard();
        view.OpenTableRequested += OnOpenTableRequested;
        view.OpenReportsRequested += (_, _) => _navigator.OpenReports();
        view.BackupRequested += (_, _) => BackupDatabase();
        view.OpenDatabaseFolderRequested += (_, _) => OpenDatabaseFolder();
        view.ResetDatabaseRequested += (_, _) => ResetDatabase();
        view.ExitRequested += (_, _) => _view.CloseView();
    }

    private void OnOpenTableRequested(object? sender, TableRequestedEventArgs args)
    {
        _navigator.OpenTable(args.Definition);
        RefreshDashboard();
    }

    private void RefreshDashboard()
    {
        try
        {
            var statistics = TableDefinitions.All
                .Select(definition => new DashboardStatistic(definition, _repository.Count(definition)))
                .ToArray();
            _view.ShowStatistics(statistics);
            _view.ShowDatabaseStatus(
                $"Рабочая база: {_repository.DatabasePath}\n" +
                "Связи Access и транзакции приложения защищают целостность данных.");
        }
        catch (Exception exception)
        {
            _view.ShowDatabaseStatus("Не удалось обновить показатели: " + exception.Message);
        }
    }

    private void BackupDatabase()
    {
        var destination = _view.RequestBackupPath($"sport_backup_{DateTime.Now:yyyyMMdd_HHmm}.accdb");
        if (destination is null)
        {
            return;
        }

        try
        {
            _applicationService.BackupDatabase(_repository.DatabasePath, destination);
            _view.ShowInformation("Резервная копия создана.");
        }
        catch (Exception exception)
        {
            _view.ShowError(exception.Message, "Ошибка резервного копирования");
        }
    }

    private void OpenDatabaseFolder()
    {
        try
        {
            _applicationService.OpenDatabaseLocation(_repository.DatabasePath);
        }
        catch (Exception exception)
        {
            _view.ShowError(exception.Message, "Ошибка открытия папки");
        }
    }

    private void ResetDatabase()
    {
        if (!_view.ConfirmResetDatabase())
        {
            return;
        }

        try
        {
            _repository.ResetFromTemplate();
            RefreshDashboard();
            _view.ShowInformation("Исходные данные восстановлены.");
        }
        catch (Exception exception)
        {
            _view.ShowError(exception.Message, "Ошибка восстановления");
        }
    }
}
