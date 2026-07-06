using System.Collections.Generic;

namespace StudentPerformanceCodeFirst.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Faculty { get; set; } = string.Empty;
    public string HeadFullName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public string BuildingNumber { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int TeachersCount { get; set; }

    public List<Teacher> Teachers { get; set; } = new();
    public List<Student> Students { get; set; } = new();
    public List<Discipline> Disciplines { get; set; } = new();
}
