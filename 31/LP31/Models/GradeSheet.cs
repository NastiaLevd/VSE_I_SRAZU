namespace LP31.Models;

public partial class GradeSheet
{
    public int Id { get; set; }

    public int? TeacherId { get; set; }

    public int? DisciplineId { get; set; }

    public int? StudentId { get; set; }

    public int? Grade { get; set; }

    public virtual Discipline? Discipline { get; set; }

    public virtual Student? Student { get; set; }

    public virtual Teacher? Teacher { get; set; }
}
