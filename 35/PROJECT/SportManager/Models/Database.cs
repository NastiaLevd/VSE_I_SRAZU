using System.Data;
using System.Data.OleDb;

namespace SportManager;

internal static class Database
{
    private static string _connectionString = string.Empty;

    public static string DatabasePath { get; private set; } = string.Empty;

    public static void Initialize(string? testDatabasePath = null)
    {
        var templatePath = Path.Combine(AppContext.BaseDirectory, "Data", "sport_access_project.accdb");
        if (!File.Exists(templatePath))
        {
            throw new FileNotFoundException("Не найден шаблон базы данных.", templatePath);
        }

        if (testDatabasePath is not null)
        {
            DatabasePath = testDatabasePath;
        }
        else
        {
            var dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SportManager");
            Directory.CreateDirectory(dataDirectory);
            DatabasePath = Path.Combine(dataDirectory, "sport_access_project.accdb");
            if (!File.Exists(DatabasePath))
            {
                File.Copy(templatePath, DatabasePath);
            }
        }

        _connectionString =
            $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={DatabasePath};Persist Security Info=False;";
        using var connection = OpenConnection();
        using var command = new OleDbCommand("SELECT Count(*) FROM [ВидыСпорта]", connection);
        _ = command.ExecuteScalar();
    }

    public static OleDbConnection OpenConnection()
    {
        var connection = new OleDbConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public static DataTable Query(string sql, params object?[] values)
    {
        using var connection = OpenConnection();
        using var command = new OleDbCommand(sql, connection);
        foreach (var value in values)
        {
            command.Parameters.AddWithValue("@value", value ?? DBNull.Value);
        }
        using var adapter = new OleDbDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static int Execute(string sql, IReadOnlyList<(OleDbType Type, object? Value)> parameters)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var command = new OleDbCommand(sql, connection, transaction);
            AddTypedParameters(command, parameters);
            var affected = command.ExecuteNonQuery();
            transaction.Commit();
            return affected;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static DataTable RunSavedQuery(
        string queryName,
        IReadOnlyList<(OleDbType Type, object? Value)>? parameters = null)
    {
        using var connection = OpenConnection();
        using var command = new OleDbCommand(queryName, connection) { CommandType = CommandType.StoredProcedure };
        AddTypedParameters(command, parameters);
        using var adapter = new OleDbDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static int ExecuteSavedQuery(
        string queryName,
        IReadOnlyList<(OleDbType Type, object? Value)>? parameters = null)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var command = new OleDbCommand(queryName, connection, transaction)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddTypedParameters(command, parameters);
            var affected = command.ExecuteNonQuery();
            transaction.Commit();
            return affected;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static int Count(string tableName)
    {
        using var connection = OpenConnection();
        using var command = new OleDbCommand($"SELECT Count(*) FROM [{tableName}]", connection);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public static void ResetFromTemplate()
    {
        var templatePath = Path.Combine(AppContext.BaseDirectory, "Data", "sport_access_project.accdb");
        File.Copy(templatePath, DatabasePath, true);
        Initialize();
    }

    private static void AddTypedParameters(
        OleDbCommand command,
        IReadOnlyList<(OleDbType Type, object? Value)>? parameters)
    {
        if (parameters is null)
        {
            return;
        }

        foreach (var parameter in parameters)
        {
            command.Parameters.Add("@value", parameter.Type).Value = parameter.Value ?? DBNull.Value;
        }
    }
}
