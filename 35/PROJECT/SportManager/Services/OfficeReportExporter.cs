using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;

namespace SportManager;

internal static class OfficeReportExporter
{
    public static void ExportWord(DataTable table, string title, string path)
    {
        object? wordObject = null;
        object? documentObject = null;
        object? tableObject = null;

        try
        {
            var wordType = Type.GetTypeFromProgID("Word.Application")
                ?? throw new InvalidOperationException("Microsoft Word не установлен.");
            wordObject = Activator.CreateInstance(wordType);
            dynamic word = wordObject!;
            word.Visible = false;
            word.DisplayAlerts = 0;

            documentObject = word.Documents.Add();
            dynamic document = documentObject!;
            dynamic selection = word.Selection;
            selection.Font.Name = "Times New Roman";
            selection.Font.Size = 16;
            selection.Font.Bold = 1;
            selection.TypeText(title);
            selection.TypeParagraph();
            selection.Font.Size = 10;
            selection.Font.Bold = 0;
            selection.TypeText($"Сформировано: {DateTime.Now:g}. Строк: {table.Rows.Count}.");
            selection.TypeParagraph();
            selection.TypeParagraph();

            tableObject = document.Tables.Add(selection.Range, table.Rows.Count + 1, table.Columns.Count);
            dynamic wordTable = tableObject!;
            wordTable.Borders.Enable = 1;

            for (var column = 0; column < table.Columns.Count; column++)
            {
                wordTable.Cell(1, column + 1).Range.Text = table.Columns[column].ColumnName;
            }

            for (var row = 0; row < table.Rows.Count; row++)
            {
                for (var column = 0; column < table.Columns.Count; column++)
                {
                    wordTable.Cell(row + 2, column + 1).Range.Text = FormatValue(table.Rows[row][column]);
                }
            }

            wordTable.Rows[1].Range.Bold = 1;
            wordTable.Rows[1].Shading.BackgroundPatternColor = ColorTranslator.ToOle(Color.FromArgb(220, 232, 225));
            wordTable.Range.Font.Name = "Times New Roman";
            wordTable.Range.Font.Size = 9;
            wordTable.AutoFitBehavior(1);
            document.SaveAs2(path, 16);
            document.Close(false);
            documentObject = null;
            word.Quit();
            wordObject = null;
        }
        finally
        {
            ReleaseCom(tableObject);
            ReleaseCom(documentObject);
            if (wordObject is not null)
            {
                try { ((dynamic)wordObject).Quit(); } catch { }
                ReleaseCom(wordObject);
            }
        }
    }

    public static void ExportExcel(DataTable table, string title, string path)
    {
        object? excelObject = null;
        object? workbookObject = null;
        object? worksheetObject = null;

        try
        {
            var excelType = Type.GetTypeFromProgID("Excel.Application")
                ?? throw new InvalidOperationException("Microsoft Excel не установлен.");
            excelObject = Activator.CreateInstance(excelType);
            dynamic excel = excelObject!;
            excel.Visible = false;
            excel.DisplayAlerts = false;

            workbookObject = excel.Workbooks.Add();
            dynamic workbook = workbookObject!;
            worksheetObject = workbook.Worksheets[1];
            dynamic worksheet = worksheetObject!;
            worksheet.Name = SafeSheetName(title);

            var values = new object[table.Rows.Count + 1, table.Columns.Count];
            for (var column = 0; column < table.Columns.Count; column++)
            {
                values[0, column] = table.Columns[column].ColumnName;
            }
            for (var row = 0; row < table.Rows.Count; row++)
            {
                for (var column = 0; column < table.Columns.Count; column++)
                {
                    var value = table.Rows[row][column];
                    values[row + 1, column] = value is DBNull ? string.Empty : value;
                }
            }

            dynamic firstCell = worksheet.Cells[1, 1];
            dynamic lastCell = worksheet.Cells[table.Rows.Count + 1, table.Columns.Count];
            dynamic range = worksheet.Range[firstCell, lastCell];
            range.Value2 = values;
            dynamic header = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, table.Columns.Count]];
            header.Font.Bold = true;
            header.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(220, 232, 225));
            range.Borders.LineStyle = 1;
            range.Columns.AutoFit();
            range.AutoFilter();
            worksheet.Rows[1].RowHeight = 24;
            excel.ActiveWindow.SplitRow = 1;
            excel.ActiveWindow.FreezePanes = true;

            workbook.SaveAs(path, 51);
            workbook.Close(false);
            workbookObject = null;
            excel.Quit();
            excelObject = null;
        }
        finally
        {
            ReleaseCom(worksheetObject);
            ReleaseCom(workbookObject);
            if (excelObject is not null)
            {
                try { ((dynamic)excelObject).Quit(); } catch { }
                ReleaseCom(excelObject);
            }
        }
    }

    private static string FormatValue(object? value) => value switch
    {
        null or DBNull => string.Empty,
        DateTime date => date.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture),
        double number => number.ToString("0.###", CultureInfo.CurrentCulture),
        _ => Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty
    };

    private static string SafeSheetName(string title)
    {
        var invalid = new[] { ':', '\\', '/', '?', '*', '[', ']' };
        var name = string.Concat(title.Select(character => invalid.Contains(character) ? '_' : character));
        return name.Length > 31 ? name[..31] : name;
    }

    private static void ReleaseCom(object? value)
    {
        if (value is not null && Marshal.IsComObject(value))
        {
            Marshal.FinalReleaseComObject(value);
        }
    }
}
