using System.Data;
using System.Data.OleDb;

namespace SportManager;

internal sealed class SportRepository : ISportRepository
{
    public string DatabasePath => Database.DatabasePath;

    public void Initialize(string? databasePath = null) => Database.Initialize(databasePath);

    public int Count(TableDefinition definition) => Database.Count(definition.TableName);

    public DataTable LoadRows(TableDefinition definition) => Database.Query(definition.ListSql);

    public DataTable LoadLookup(FieldDefinition field)
    {
        if (string.IsNullOrWhiteSpace(field.LookupSql))
        {
            throw new InvalidOperationException($"Для поля «{field.Label}» не определён источник списка.");
        }

        return Database.Query(field.LookupSql);
    }

    public IReadOnlyDictionary<string, object?>? LoadRecord(TableDefinition definition, int id)
    {
        var columns = string.Join(", ", definition.Fields.Select(field => $"[{field.Name}]"));
        var table = Database.Query(
            $"SELECT {columns} FROM [{definition.TableName}] WHERE [{definition.KeyName}] = ?",
            id);
        if (table.Rows.Count == 0)
        {
            return null;
        }

        var row = table.Rows[0];
        return definition.Fields.ToDictionary(field => field.Name, field => (object?)row[field.Name]);
    }

    public int SaveRecord(
        TableDefinition definition,
        int? id,
        IReadOnlyDictionary<string, object?> values)
    {
        var parameters = definition.Fields
            .Select(field => (field.DbType, values[field.Name]))
            .ToList();

        if (id.HasValue)
        {
            var assignments = string.Join(", ", definition.Fields.Select(field => $"[{field.Name}] = ?"));
            parameters.Add((OleDbType.Integer, id.Value));
            Database.Execute(
                $"UPDATE [{definition.TableName}] SET {assignments} WHERE [{definition.KeyName}] = ?",
                parameters);
            return id.Value;
        }

        var columns = string.Join(", ", definition.Fields.Select(field => $"[{field.Name}]"));
        var placeholders = string.Join(", ", definition.Fields.Select(_ => "?"));
        Database.Execute(
            $"INSERT INTO [{definition.TableName}] ({columns}) VALUES ({placeholders})",
            parameters);
        var last = Database.Query($"SELECT Max([{definition.KeyName}]) AS [Код] FROM [{definition.TableName}]");
        return Convert.ToInt32(last.Rows[0][0]);
    }

    public void DeleteRecord(TableDefinition definition, int id) =>
        Database.Execute(
            $"DELETE FROM [{definition.TableName}] WHERE [{definition.KeyName}] = ?",
            new[] { (OleDbType.Integer, (object?)id) });

    public DataTable RunQuery(QueryDefinition query, string? surname = null)
    {
        IReadOnlyList<(OleDbType Type, object? Value)>? parameters = query.Kind == QueryKind.Surname
            ? new[] { (OleDbType.VarWChar, (object?)surname) }
            : null;
        return Database.RunSavedQuery(query.Name, parameters);
    }

    public int RunAction(QueryDefinition query, string? surname = null, string? rank = null)
    {
        IReadOnlyList<(OleDbType Type, object? Value)>? parameters = query.Kind == QueryKind.UpdateRank
            ? new[]
            {
                (OleDbType.VarWChar, (object?)surname),
                (OleDbType.VarWChar, (object?)rank)
            }
            : null;
        return Database.ExecuteSavedQuery(query.Name, parameters);
    }

    public void ResetFromTemplate() => Database.ResetFromTemplate();
}
