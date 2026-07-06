using System.Data;

namespace SportManager;

internal sealed class QueryReportsController
{
    private readonly IQueryReportsView _view;
    private readonly ISportRepository _repository;
    private readonly IReportExporter _exporter;
    private readonly IApplicationService _applicationService;
    private readonly bool _runOnOpen;
    private DataTable? _result;

    public QueryReportsController(
        IQueryReportsView view,
        ISportRepository repository,
        IReportExporter exporter,
        IApplicationService applicationService,
        bool runOnOpen = false)
    {
        _view = view;
        _repository = repository;
        _exporter = exporter;
        _applicationService = applicationService;
        _runOnOpen = runOnOpen;

        view.ViewReady += (_, _) => InitializeView();
        view.SelectedQueryChanged += (_, _) => SelectQuery();
        view.RunRequested += (_, _) => RunQuery();
        view.ExportWordRequested += (_, _) => Export(true);
        view.ExportExcelRequested += (_, _) => Export(false);
    }

    private void InitializeView()
    {
        _view.SetQueries(QueryDefinitions.All);
        SelectQuery();
        if (_runOnOpen)
        {
            RunQuery();
        }
    }

    private void SelectQuery()
    {
        var query = _view.SelectedQuery;
        if (query is null)
        {
            return;
        }

        _view.ShowQueryDescription(query);
        _result = null;
        _view.ClearResult();
        _view.EnableExport(false);
        _view.ShowStatus(query.Kind is QueryKind.UpdateRank or QueryKind.DeleteOld
            ? "Запрос изменяет данные. Перед выполнением потребуется подтверждение."
            : "Нажмите «Выполнить», чтобы получить результат.");
    }

    private void RunQuery()
    {
        var query = _view.SelectedQuery;
        if (query is null)
        {
            return;
        }

        try
        {
            switch (query.Kind)
            {
                case QueryKind.Select:
                    ShowResult(_repository.RunQuery(query));
                    break;
                case QueryKind.Surname:
                    RequireSurname();
                    ShowResult(_repository.RunQuery(query, _view.Surname.Trim()));
                    break;
                case QueryKind.UpdateRank:
                    RunUpdate(query);
                    break;
                case QueryKind.DeleteOld:
                    RunDelete(query);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        catch (Exception exception)
        {
            _view.ShowError(exception.Message);
        }
    }

    private void RunUpdate(QueryDefinition query)
    {
        RequireSurname();
        if (string.IsNullOrWhiteSpace(_view.Rank))
        {
            throw new InvalidOperationException("Введите новый разряд.");
        }

        var surname = _view.Surname.Trim();
        var rank = _view.Rank.Trim();
        if (!_view.Confirm(
                $"Присвоить разряд «{rank}» спортсменам с фамилией «{surname}»?",
                "Подтверждение"))
        {
            return;
        }

        ShowAffected("Обновлено", _repository.RunAction(query, surname, rank), query.Title);
    }

    private void RunDelete(QueryDefinition query)
    {
        if (!_view.Confirm(
                "Удалить все результаты участия до 1 января 2018 года? Отменить операцию нельзя.",
                "Подтверждение удаления",
                true))
        {
            return;
        }

        ShowAffected("Удалено", _repository.RunAction(query), query.Title);
    }

    private void RequireSurname()
    {
        if (string.IsNullOrWhiteSpace(_view.Surname))
        {
            throw new InvalidOperationException("Введите фамилию спортсмена.");
        }
    }

    private void ShowAffected(string action, int count, string title)
    {
        var message = $"{action} записей: {count}.";
        _view.ShowStatus(message);
        _view.ShowInformation(message, title);
    }

    private void ShowResult(DataTable table)
    {
        _result = table;
        _view.ShowResult(table);
        _view.ShowStatus($"Получено строк: {table.Rows.Count}. Столбцов: {table.Columns.Count}.");
        _view.EnableExport(table.Columns.Count > 0);
    }

    private void Export(bool word)
    {
        var query = _view.SelectedQuery;
        if (_result is null || query is null)
        {
            return;
        }

        var path = _view.RequestExportPath(query.Title, word);
        if (path is null)
        {
            return;
        }

        try
        {
            if (word)
            {
                _exporter.ExportWord(_result, query.Title, path);
            }
            else
            {
                _exporter.ExportExcel(_result, query.Title, path);
            }

            _view.ShowStatus($"Отчет сохранен: {path}");
            if (_view.ConfirmOpenExport())
            {
                _applicationService.OpenFile(path);
            }
        }
        catch (Exception exception)
        {
            _view.ShowError(exception.Message, "Ошибка экспорта");
        }
    }
}
