using System.Data;

namespace SportManager;

internal interface ISportRepository
{
    string DatabasePath { get; }

    void Initialize(string? databasePath = null);
    int Count(TableDefinition definition);
    DataTable LoadRows(TableDefinition definition);
    DataTable LoadLookup(FieldDefinition field);
    IReadOnlyDictionary<string, object?>? LoadRecord(TableDefinition definition, int id);
    int SaveRecord(TableDefinition definition, int? id, IReadOnlyDictionary<string, object?> values);
    void DeleteRecord(TableDefinition definition, int id);
    DataTable RunQuery(QueryDefinition query, string? surname = null);
    int RunAction(QueryDefinition query, string? surname = null, string? rank = null);
    void ResetFromTemplate();
}
