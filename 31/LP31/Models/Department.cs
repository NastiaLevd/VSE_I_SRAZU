using System.Collections.Generic;

namespace LP31.Models;

public partial class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Faculty { get; set; }

    public string? HeadFullName { get; set; }

    public string? RoomNumber { get; set; }

    public string? BuildingNumber { get; set; }

    public string? Phone { get; set; }

    public int? TeachersCount { get; set; }

    public virtual ICollection<Discipline> Disciplines { get; set; } = new List<Discipline>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
