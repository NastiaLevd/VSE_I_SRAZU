using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;
using StudentPerformanceCodeFirst.Models;

namespace StudentPerformanceCodeFirst.Services;

public static class WordReportService
{
    public static void CreateReport(string filePath, IEnumerable<ReportRow> rows)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        using var archive = ZipFile.Open(filePath, ZipArchiveMode.Create);
        AddTextEntry(archive, "[Content_Types].xml", ContentTypesXml);
        AddTextEntry(archive, "_rels/.rels", RelationshipsXml);
        AddTextEntry(archive, "word/_rels/document.xml.rels", DocumentRelationshipsXml);
        AddTextEntry(archive, "word/document.xml", BuildDocumentXml(rows.ToList()));
    }

    private static string BuildDocumentXml(List<ReportRow> rows)
    {
        var tableRows = new StringBuilder();
        tableRows.Append(CreateTableRow("Студент", "Кафедра студента", "Дисциплина", "Преподаватель", "Оценка"));

        foreach (var row in rows)
        {
            tableRows.Append(CreateTableRow(
                row.StudentFullName,
                row.StudentDepartment,
                row.DisciplineName,
                row.TeacherFullName,
                row.Grade.ToString()));
        }

        return $@"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<w:document xmlns:w=""http://schemas.openxmlformats.org/wordprocessingml/2006/main"">
  <w:body>
    <w:p>
      <w:r>
        <w:t>Отчет по успеваемости студентов кафедры</w:t>
      </w:r>
    </w:p>
    <w:tbl>
      <w:tblPr>
        <w:tblBorders>
          <w:top w:val=""single"" w:sz=""4"" w:space=""0"" w:color=""auto""/>
          <w:left w:val=""single"" w:sz=""4"" w:space=""0"" w:color=""auto""/>
          <w:bottom w:val=""single"" w:sz=""4"" w:space=""0"" w:color=""auto""/>
          <w:right w:val=""single"" w:sz=""4"" w:space=""0"" w:color=""auto""/>
          <w:insideH w:val=""single"" w:sz=""4"" w:space=""0"" w:color=""auto""/>
          <w:insideV w:val=""single"" w:sz=""4"" w:space=""0"" w:color=""auto""/>
        </w:tblBorders>
      </w:tblPr>
      {tableRows}
    </w:tbl>
    <w:sectPr/>
  </w:body>
</w:document>";
    }

    private static string CreateTableRow(params string[] values)
    {
        var cells = values.Select(value =>
            $"<w:tc><w:p><w:r><w:t>{SecurityElement.Escape(value)}</w:t></w:r></w:p></w:tc>");

        return $"<w:tr>{string.Concat(cells)}</w:tr>";
    }

    private static void AddTextEntry(ZipArchive archive, string path, string text)
    {
        var entry = archive.CreateEntry(path);
        using var stream = entry.Open();
        using var writer = new StreamWriter(stream, Encoding.UTF8);
        writer.Write(text);
    }

    private const string ContentTypesXml = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Types xmlns=""http://schemas.openxmlformats.org/package/2006/content-types"">
  <Default Extension=""rels"" ContentType=""application/vnd.openxmlformats-package.relationships+xml""/>
  <Default Extension=""xml"" ContentType=""application/xml""/>
  <Override PartName=""/word/document.xml"" ContentType=""application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml""/>
</Types>";

    private const string RelationshipsXml = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships"">
  <Relationship Id=""rId1"" Type=""http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument"" Target=""word/document.xml""/>
</Relationships>";

    private const string DocumentRelationshipsXml = @"<?xml version=""1.0"" encoding=""UTF-8"" standalone=""yes""?>
<Relationships xmlns=""http://schemas.openxmlformats.org/package/2006/relationships""/>";
}
