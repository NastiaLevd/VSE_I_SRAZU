using System.Data;
using System.Globalization;

namespace SportManager;

internal sealed class TableEditorController
{
    private readonly ITableEditorView _view;
    private readonly ISportRepository _repository;
    private readonly TableDefinition _definition;
    private DataTable? _data;
    private int? _currentId;

    public TableEditorController(
        ITableEditorView view,
        ISportRepository repository,
        TableDefinition definition)
    {
        _view = view;
        _repository = repository;
        _definition = definition;

        view.ViewReady += (_, _) => InitializeView();
        view.RefreshRequested += (_, _) => LoadRows(_currentId);
        view.SearchChanged += (_, _) => ApplyFilter();
        view.SelectionChanged += (_, _) => LoadSelectedRecord();
        view.NewRequested += (_, _) => NewRecord();
        view.SaveRequested += (_, _) => SaveRecord();
        view.DeleteRequested += (_, _) => DeleteRecord();
    }

    private void InitializeView()
    {
        try
        {
            foreach (var field in _definition.Fields.Where(field => field.Kind == EditorKind.Lookup))
            {
                _view.BindLookup(field.Name, _repository.LoadLookup(field));
            }

            LoadRows();
        }
        catch (Exception exception)
        {
            ShowDataError(exception);
        }
    }

    private void LoadRows(int? selectId = null)
    {
        try
        {
            _data = _repository.LoadRows(_definition);
            ApplyFilter(selectId);
            if (_data.Rows.Count == 0)
            {
                NewRecord();
            }
        }
        catch (Exception exception)
        {
            ShowDataError(exception);
        }
    }

    private void ApplyFilter(int? selectId = null)
    {
        if (_data is null)
        {
            return;
        }

        var text = _view.SearchText.Trim().Replace("'", "''").Replace("[", "[[]");
        if (text.Length == 0)
        {
            _data.DefaultView.RowFilter = string.Empty;
        }
        else
        {
            var stringColumns = _data.Columns.Cast<DataColumn>()
                .Where(column => column.DataType == typeof(string))
                .Select(column => $"Convert([{column.ColumnName}], 'System.String') LIKE '%{text}%'");
            _data.DefaultView.RowFilter = string.Join(" OR ", stringColumns);
        }

        _view.ShowRows(_data.DefaultView, selectId);
    }

    private void LoadSelectedRecord()
    {
        var id = _view.SelectedRecordId;
        if (!id.HasValue || _currentId == id)
        {
            return;
        }

        try
        {
            var values = _repository.LoadRecord(_definition, id.Value);
            if (values is null)
            {
                return;
            }

            _currentId = id;
            _view.ShowRecord(id.Value, values);
        }
        catch (Exception exception)
        {
            ShowDataError(exception);
        }
    }

    private void NewRecord()
    {
        _currentId = null;
        _view.ShowNewRecord();
    }

    private void SaveRecord()
    {
        try
        {
            var values = ParseValues(_view.ReadFieldValues());
            var savedId = _repository.SaveRecord(_definition, _currentId, values);
            _currentId = savedId;
            LoadRows(savedId);
            _view.ShowInformation("Запись сохранена.");
        }
        catch (Exception exception)
        {
            ShowDataError(exception);
        }
    }

    private IReadOnlyDictionary<string, object?> ParseValues(IReadOnlyDictionary<string, object?> rawValues)
    {
        var result = new Dictionary<string, object?>();
        foreach (var field in _definition.Fields)
        {
            rawValues.TryGetValue(field.Name, out var raw);
            object? value = field.Kind switch
            {
                EditorKind.Text => ParseText(raw),
                EditorKind.Integer => ParseInteger(field, raw),
                EditorKind.Number => ParseNumber(field, raw),
                EditorKind.Date => raw,
                EditorKind.Boolean => raw is true,
                EditorKind.Lookup => raw,
                _ => throw new ArgumentOutOfRangeException()
            };

            if (field.Required && (value is null || value is string text && text.Length == 0))
            {
                throw new InvalidOperationException($"Заполните обязательное поле «{field.Label}».");
            }

            result[field.Name] = value;
        }

        return result;
    }

    private static string? ParseText(object? raw)
    {
        var text = Convert.ToString(raw, CultureInfo.CurrentCulture)?.Trim();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    private static int? ParseInteger(FieldDefinition field, object? raw)
    {
        var text = Convert.ToString(raw, CultureInfo.CurrentCulture)?.Trim() ?? string.Empty;
        if (text.Length == 0)
        {
            return null;
        }

        return int.TryParse(text, out var value)
            ? value
            : throw new InvalidOperationException($"Поле «{field.Label}» должно содержать целое число.");
    }

    private static double? ParseNumber(FieldDefinition field, object? raw)
    {
        var text = (Convert.ToString(raw, CultureInfo.CurrentCulture) ?? string.Empty).Trim().Replace(',', '.');
        if (text.Length == 0)
        {
            return null;
        }

        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            ? value
            : throw new InvalidOperationException($"Поле «{field.Label}» должно содержать число.");
    }

    private void DeleteRecord()
    {
        if (!_currentId.HasValue)
        {
            _view.ShowInformation("Сначала выберите запись.");
            return;
        }

        if (!_view.ConfirmDelete())
        {
            return;
        }

        try
        {
            _repository.DeleteRecord(_definition, _currentId.Value);
            NewRecord();
            LoadRows();
        }
        catch (Exception exception)
        {
            ShowDataError(exception);
        }
    }

    private void ShowDataError(Exception exception)
    {
        var message = exception.Message.Contains("related records", StringComparison.OrdinalIgnoreCase) ||
                      exception.Message.Contains("связанных", StringComparison.OrdinalIgnoreCase)
            ? "Запись используется в связанных таблицах и не может быть удалена. Сначала удалите зависимые записи."
            : exception.Message;
        _view.ShowError(message);
    }
}
