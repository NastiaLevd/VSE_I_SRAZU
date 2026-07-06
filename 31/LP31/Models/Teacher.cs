using System.Collections.Generic;

namespace LP31.Models;

public partial class Teacher
{
    public int Id { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public int? DepartmentId { get; set; }

    public int? BirthYear { get; set; }

    public int? EmploymentYear { get; set; }

    public int? Experience { get; set; }

    public string? Position { get; set; }

    public string? Gender { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Phone { get; set; }

    public virtual Department? Department { get; set; }

    public virtual ICollection<GradeSheet> GradeSheets { get; set; } = new List<GradeSheet>();
}
