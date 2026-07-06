namespace StudentPerformanceCodeFirst.Models;

public class ReportRow
{
    public string StudentFullName { get; set; } = string.Empty;
    public string StudentDepartment { get; set; } = string.Empty;
    public string DisciplineName { get; set; } = string.Empty;
    public string TeacherFullName { get; set; } = string.Empty;
    public int Grade { get; set; }
}
