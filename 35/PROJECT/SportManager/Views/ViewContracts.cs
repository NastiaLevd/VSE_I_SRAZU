using System.Data;

namespace SportManager;

internal sealed class TableRequestedEventArgs(TableDefinition definition) : EventArgs
{
    public TableDefinition Definition { get; } = definition;
}

internal interface IApplicationView : IDisposable
{
    void Run();
}

internal interface IMainView : IApplicationView
{
    event EventHandler? ViewReady;
    event EventHandler? ViewActivated;
    event EventHandler<TableRequestedEventArgs>? OpenTableRequested;
    event EventHandler? OpenReportsRequested;
    event EventHandler? BackupRequested;
    event EventHandler? OpenDatabaseFolderRequested;
    event EventHandler? ResetDatabaseRequested;
    event EventHandler? ExitRequested;

    void ShowStatistics(IReadOnlyList<DashboardStatistic> statistics);
    void ShowDatabaseStatus(string text);
    string? RequestBackupPath(string suggestedFileName);
    bool ConfirmResetDatabase();
    void ShowInformation(string message, string title = "Спортивная база");
    void ShowError(string message, string title);
    void CloseView();
}

internal interface ITableEditorView : IApplicationView
{
    event EventHandler? ViewReady;
    event EventHandler? RefreshRequested;
    event EventHandler? SearchChanged;
    event EventHandler? SelectionChanged;
    event EventHandler? NewRequested;
    event EventHandler? SaveRequested;
    event EventHandler? DeleteRequested;

    string SearchText { get; }
    int? SelectedRecordId { get; }

    IReadOnlyDictionary<string, object?> ReadFieldValues();
    void BindLookup(string fieldName, DataTable values);
    void ShowRows(DataView rows, int? selectedId = null);
    void ShowRecord(int id, IReadOnlyDictionary<string, object?> values);
    void ShowNewRecord();
    bool ConfirmDelete();
    void ShowInformation(string message);
    void ShowError(string message);
    void ShowModal();
}

internal interface IQueryReportsView : IApplicationView
{
    event EventHandler? ViewReady;
    event EventHandler? SelectedQueryChanged;
    event EventHandler? RunRequested;
    event EventHandler? ExportWordRequested;
    event EventHandler? ExportExcelRequested;

    QueryDefinition? SelectedQuery { get; }
    string Surname { get; }
    string Rank { get; }

    void SetQueries(IReadOnlyList<QueryDefinition> queries);
    void ShowQueryDescription(QueryDefinition query);
    void ClearResult();
    void ShowResult(DataTable table);
    void ShowStatus(string text);
    void EnableExport(bool enabled);
    bool Confirm(string message, string title, bool warning = false);
    string? RequestExportPath(string title, bool word);
    bool ConfirmOpenExport();
    void ShowInformation(string message, string title);
    void ShowError(string message, string title = "Ошибка выполнения запроса");
    void ShowModal();
}
