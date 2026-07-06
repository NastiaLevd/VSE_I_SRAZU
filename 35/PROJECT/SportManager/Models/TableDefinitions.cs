using System.Data.OleDb;

namespace SportManager;

internal enum EditorKind
{
    Text,
    Integer,
    Number,
    Date,
    Boolean,
    Lookup
}

internal sealed record FieldDefinition(
    string Name,
    string Label,
    EditorKind Kind,
    OleDbType DbType,
    bool Required = false,
    string? LookupSql = null);

internal sealed record TableDefinition(
    string TableName,
    string Title,
    string KeyName,
    string ListSql,
    IReadOnlyList<FieldDefinition> Fields,
    string Description);

internal static class TableDefinitions
{
    public static readonly TableDefinition Sports = new(
        "ВидыСпорта",
        "Виды спорта",
        "КодВидаСпорта",
        "SELECT [КодВидаСпорта] AS [Код], [НазваниеВида] AS [Название], " +
        "[ЕдиницаИзмерения] AS [Единица], [МировойРекорд] AS [Мировой рекорд], " +
        "[ДатаРекорда] AS [Дата рекорда], [ЛучшийМеньше] AS [Меньше — лучше] " +
        "FROM [ВидыСпорта] ORDER BY [НазваниеВида]",
        new[]
        {
            new FieldDefinition("НазваниеВида", "Название вида спорта", EditorKind.Text, OleDbType.VarWChar, true),
            new FieldDefinition("ЕдиницаИзмерения", "Единица измерения", EditorKind.Text, OleDbType.VarWChar, true),
            new FieldDefinition("МировойРекорд", "Мировой рекорд", EditorKind.Number, OleDbType.Double),
            new FieldDefinition("ДатаРекорда", "Дата установления", EditorKind.Date, OleDbType.Date),
            new FieldDefinition("ЛучшийМеньше", "Меньший результат считается лучшим", EditorKind.Boolean, OleDbType.Boolean)
        },
        "Справочник дисциплин, единиц измерения и мировых рекордов.");

    public static readonly TableDefinition Athletes = new(
        "Спортсмены",
        "Спортсмены",
        "КодСпортсмена",
        "SELECT [КодСпортсмена] AS [Код], [ФИО], [ГодРождения] AS [Год рождения], " +
        "[Команда], [СпортивныйРазряд] AS [Спортивный разряд] FROM [Спортсмены] ORDER BY [ФИО]",
        new[]
        {
            new FieldDefinition("ФИО", "Фамилия, имя, отчество", EditorKind.Text, OleDbType.VarWChar, true),
            new FieldDefinition("ГодРождения", "Год рождения", EditorKind.Integer, OleDbType.SmallInt),
            new FieldDefinition("Команда", "Команда", EditorKind.Text, OleDbType.VarWChar),
            new FieldDefinition("СпортивныйРазряд", "Спортивный разряд", EditorKind.Text, OleDbType.VarWChar)
        },
        "Карточки спортсменов, команды и присвоенные разряды.");

    public static readonly TableDefinition Competitions = new(
        "Соревнования",
        "Соревнования",
        "КодСоревнования",
        "SELECT s.[КодСоревнования] AS [Код], s.[Наименование], v.[НазваниеВида] AS [Вид спорта], " +
        "s.[ДатаПроведения] AS [Дата], s.[Город], s.[МестоПроведения] AS [Место проведения] " +
        "FROM [Соревнования] AS s INNER JOIN [ВидыСпорта] AS v " +
        "ON s.[КодВидаСпорта] = v.[КодВидаСпорта] ORDER BY s.[ДатаПроведения] DESC",
        new[]
        {
            new FieldDefinition("Наименование", "Наименование", EditorKind.Text, OleDbType.VarWChar, true),
            new FieldDefinition("КодВидаСпорта", "Вид спорта", EditorKind.Lookup, OleDbType.Integer, true,
                "SELECT [КодВидаСпорта] AS [Код], [НазваниеВида] AS [Название] FROM [ВидыСпорта] ORDER BY [НазваниеВида]"),
            new FieldDefinition("ДатаПроведения", "Дата проведения", EditorKind.Date, OleDbType.Date),
            new FieldDefinition("Город", "Город", EditorKind.Text, OleDbType.VarWChar),
            new FieldDefinition("МестоПроведения", "Место проведения", EditorKind.Text, OleDbType.VarWChar)
        },
        "Календарь соревнований с привязкой к виду спорта.");

    public static readonly TableDefinition Participation = new(
        "Участие",
        "Результаты участия",
        "КодУчастия",
        "SELECT u.[КодУчастия] AS [Код], a.[ФИО] AS [Спортсмен], c.[Наименование] AS [Соревнование], " +
        "v.[НазваниеВида] AS [Вид спорта], u.[ПоказанныйРезультат] AS [Результат], " +
        "u.[ЗанятоеМесто] AS [Место] FROM (([Участие] AS u " +
        "INNER JOIN [Спортсмены] AS a ON u.[КодСпортсмена] = a.[КодСпортсмена]) " +
        "INNER JOIN [Соревнования] AS c ON u.[КодСоревнования] = c.[КодСоревнования]) " +
        "INNER JOIN [ВидыСпорта] AS v ON c.[КодВидаСпорта] = v.[КодВидаСпорта] " +
        "ORDER BY c.[ДатаПроведения] DESC, u.[ЗанятоеМесто]",
        new[]
        {
            new FieldDefinition("КодСпортсмена", "Спортсмен", EditorKind.Lookup, OleDbType.Integer, true,
                "SELECT [КодСпортсмена] AS [Код], [ФИО] AS [Название] FROM [Спортсмены] ORDER BY [ФИО]"),
            new FieldDefinition("КодСоревнования", "Соревнование", EditorKind.Lookup, OleDbType.Integer, true,
                "SELECT [КодСоревнования] AS [Код], [Наименование] & ' — ' & Format([ДатаПроведения], 'dd.mm.yyyy') AS [Название] " +
                "FROM [Соревнования] ORDER BY [ДатаПроведения] DESC"),
            new FieldDefinition("ПоказанныйРезультат", "Показанный результат", EditorKind.Number, OleDbType.Double),
            new FieldDefinition("ЗанятоеМесто", "Занятое место", EditorKind.Integer, OleDbType.SmallInt)
        },
        "Связь спортсменов и соревнований: результат и занятое место.");

    public static IReadOnlyList<TableDefinition> All { get; } =
        new[] { Sports, Athletes, Competitions, Participation };
}
