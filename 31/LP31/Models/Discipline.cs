using System.Collections.Generic;

namespace LP31.Models;

public partial class Discipline
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? DepartmentId { get; set; }

    public int? HoursCount { get; set; }

    public string? FinalControlType { get; set; }

    public virtual Department? Department { get; set; }

    public virtual ICollection<GradeSheet> GradeSheets { get; set; } = new List<GradeSheet>();
}
