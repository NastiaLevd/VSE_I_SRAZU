namespace SportManager;

internal enum QueryKind
{
    Select,
    Surname,
    UpdateRank,
    DeleteOld
}

internal sealed record QueryDefinition(string Title, string Name, QueryKind Kind, string Description);

internal static class QueryDefinitions
{
    public static IReadOnlyList<QueryDefinition> All { get; } = new[]
    {
        new QueryDefinition("Распределение мест", "Запрос_РаспределениеМест", QueryKind.Select,
            "Открытый чемпионат по шахматам, Екатеринбург, 2019 год."),
        new QueryDefinition("Спортсмены более чем в 3 видах", "Запрос_СпортсменыБолее3Видов", QueryKind.Select,
            "Спортсмены, выступавшие более чем в трех разных видах спорта."),
        new QueryDefinition("Превышение мировых рекордов", "Запрос_ПревышениеРекордов", QueryKind.Select,
            "Выступления с результатом лучше действующего мирового рекорда."),
        new QueryDefinition("Лучший результат Караваева", "Запрос_ЛучшийПоказательКараваева", QueryKind.Select,
            "Лучший показатель спортсмена Караваева в беге."),
        new QueryDefinition("Выступления по фамилии", "Запрос_Параметрический_Фамилия", QueryKind.Surname,
            "Параметрический поиск всех выступлений спортсмена."),
        new QueryDefinition("Перекрестный отчет", "Запрос_Перекрестный_ВыступленияПоВидам", QueryKind.Select,
            "Количество выступлений каждого спортсмена по видам спорта."),
        new QueryDefinition("Итоговый отчет соревнований", "Запрос_ДляОтчета", QueryKind.Select,
            "Полный перечень соревнований, участников, результатов и мест."),
        new QueryDefinition("Разные виды спорта", "Запрос_СпортсменВид_Разные", QueryKind.Select,
            "Уникальные пары «спортсмен — вид спорта»."),
        new QueryDefinition("Изменить спортивный разряд", "Запрос_ОбновитьРазряд", QueryKind.UpdateRank,
            "Групповое присвоение нового разряда спортсменам по фамилии."),
        new QueryDefinition("Удалить результаты до 2018 года", "Запрос_УдалитьУчастиеДо2018", QueryKind.DeleteOld,
            "Удаление старых результатов с обязательным подтверждением.")
    };
}
