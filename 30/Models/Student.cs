using System.Collections.Generic;

namespace StudentPerformanceCodeFirst.Models;

public class Student
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int BirthYear { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public Department? Department { get; set; }
    public List<GradeSheet> GradeSheets { get; set; } = new();
}
