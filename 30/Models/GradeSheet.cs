namespace StudentPerformanceCodeFirst.Models;

public class GradeSheet
{
    public int Id { get; set; }
    public int TeacherId { get; set; }
    public int DisciplineId { get; set; }
    public int StudentId { get; set; }
    public int Grade { get; set; }

    public Teacher? Teacher { get; set; }
    public Discipline? Discipline { get; set; }
    public Student? Student { get; set; }
}
