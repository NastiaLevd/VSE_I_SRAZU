using System.Collections.Generic;

namespace StudentPerformanceCodeFirst.Models;

public class Discipline
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int HoursCount { get; set; }
    public string FinalControlType { get; set; } = string.Empty;

    public Department? Department { get; set; }
    public List<GradeSheet> GradeSheets { get; set; } = new();
}
