using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows;
using System.Windows.Input;
using LP31.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace LP31.ViewModels;

public class MainViewModel : ViewModelBase
{
    private AppDbContext _db = new();

    public ObservableCollection<Department> Departments { get; set; } = new();

    public ObservableCollection<Teacher> Teachers { get; set; } = new();

    public ObservableCollection<Student> Students { get; set; } = new();

    public ObservableCollection<Discipline> Disciplines { get; set; } = new();

    public ObservableCollection<GradeSheet> GradeSheets { get; set; } = new();

    public ObservableCollection<ReportRow> ReportRows { get; set; } = new();

    public ICommand LoadCommand { get; }

    public ICommand AddDepartmentCommand { get; }

    public ICommand AddTeacherCommand { get; }

    public ICommand AddStudentCommand { get; }

    public ICommand AddDisciplineCommand { get; }

    public ICommand AddGradeSheetCommand { get; }

    public ICommand DeleteDepartmentCommand { get; }

    public ICommand DeleteTeacherCommand { get; }

    public ICommand DeleteStudentCommand { get; }

    public ICommand DeleteDisciplineCommand { get; }

    public ICommand DeleteGradeSheetCommand { get; }

    public ICommand SaveCommand { get; }

    public ICommand RefreshReportCommand { get; }

    public ICommand ExportReportCommand { get; }

    public MainViewModel()
    {
        LoadCommand = new RelayCommand(_ => LoadAll());
        SaveCommand = new RelayCommand(_ => SaveChanges());
        RefreshReportCommand = new RelayCommand(_ => LoadReport());
        ExportReportCommand = new RelayCommand(_ => ExportReportToWord());

        AddDepartmentCommand = new RelayCommand(_ => AddDepartment());
        AddTeacherCommand = new RelayCommand(_ => AddTeacher());
        AddStudentCommand = new RelayCommand(_ => AddStudent());
        AddDisciplineCommand = new RelayCommand(_ => AddDiscipline());
        AddGradeSheetCommand = new RelayCommand(_ => AddGradeSheet());

        DeleteDepartmentCommand = new RelayCommand(item => DeleteEntity(item, Departments));
        DeleteTeacherCommand = new RelayCommand(item => DeleteEntity(item, Teachers));
        DeleteStudentCommand = new RelayCommand(item => DeleteEntity(item, Students));
        DeleteDisciplineCommand = new RelayCommand(item => DeleteEntity(item, Disciplines));
        DeleteGradeSheetCommand = new RelayCommand(item => DeleteEntity(item, GradeSheets));
    }

    public void LoadAll()
    {
        try
        {
            _db.Dispose();
            AppDbContext.CreateDatabaseIfMissing();
            _db = new AppDbContext();

            Departments = new ObservableCollection<Department>(_db.Departments.ToList());
            Teachers = new ObservableCollection<Teacher>(_db.Teachers.ToList());
            Students = new ObservableCollection<Student>(_db.Students.ToList());
            Disciplines = new ObservableCollection<Discipline>(_db.Disciplines.ToList());
            GradeSheets = new ObservableCollection<GradeSheet>(_db.GradeSheets.ToList());

            OnPropertyChanged(nameof(Departments));
            OnPropertyChanged(nameof(Teachers));
            OnPropertyChanged(nameof(Students));
            OnPropertyChanged(nameof(Disciplines));
            OnPropertyChanged(nameof(GradeSheets));

            LoadReport();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить данные.\n\n" + GetFullExceptionMessage(ex));
        }
    }

    private void SaveChanges()
    {
        try
        {
            _db.SaveChanges();
            MessageBox.Show("Изменения сохранены.");
            LoadAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка сохранения:\n\n" + GetFullExceptionMessage(ex));
        }
    }

    private void AddDepartment()
    {
        var item = new Department { Name = "Новая кафедра" };
        _db.Departments.Add(item);
        Departments.Add(item);
    }

    private void AddTeacher()
    {
        var item = new Teacher { LastName = "Фамилия", FirstName = "Имя", DepartmentId = Departments.FirstOrDefault()?.Id };
        _db.Teachers.Add(item);
        Teachers.Add(item);
    }

    private void AddStudent()
    {
        var item = new Student { LastName = "Фамилия", FirstName = "Имя", DepartmentId = Departments.FirstOrDefault()?.Id };
        _db.Students.Add(item);
        Students.Add(item);
    }

    private void AddDiscipline()
    {
        var item = new Discipline { Name = "Новая дисциплина", DepartmentId = Departments.FirstOrDefault()?.Id };
        _db.Disciplines.Add(item);
        Disciplines.Add(item);
    }

    private void AddGradeSheet()
    {
        var item = new GradeSheet
        {
            TeacherId = Teachers.FirstOrDefault()?.Id,
            DisciplineId = Disciplines.FirstOrDefault()?.Id,
            StudentId = Students.FirstOrDefault()?.Id,
            Grade = 5
        };
        _db.GradeSheets.Add(item);
        GradeSheets.Add(item);
    }

    private void DeleteEntity<T>(object? item, ObservableCollection<T> collection) where T : class
    {
        if (item is not T entity)
        {
            return;
        }

        switch (entity)
        {
            case Department department:
                DeleteDepartmentWithRelatedData(department);
                break;
            case Teacher teacher:
                DeleteGradeSheets(g => g.TeacherId == teacher.Id);
                _db.Teachers.Remove(teacher);
                Teachers.Remove(teacher);
                break;
            case Student student:
                DeleteGradeSheets(g => g.StudentId == student.Id);
                _db.Students.Remove(student);
                Students.Remove(student);
                break;
            case Discipline discipline:
                DeleteGradeSheets(g => g.DisciplineId == discipline.Id);
                _db.Disciplines.Remove(discipline);
                Disciplines.Remove(discipline);
                break;
            case GradeSheet gradeSheet:
                _db.GradeSheets.Remove(gradeSheet);
                GradeSheets.Remove(gradeSheet);
                break;
            default:
                _db.Remove(entity);
                collection.Remove(entity);
                break;
        }
    }

    private void DeleteDepartmentWithRelatedData(Department department)
    {
        var teacherIds = Teachers.Where(t => t.DepartmentId == department.Id).Select(t => t.Id).ToList();
        var studentIds = Students.Where(s => s.DepartmentId == department.Id).Select(s => s.Id).ToList();
        var disciplineIds = Disciplines.Where(d => d.DepartmentId == department.Id).Select(d => d.Id).ToList();

        DeleteGradeSheets(g =>
            g.TeacherId.HasValue && teacherIds.Contains(g.TeacherId.Value) ||
            g.StudentId.HasValue && studentIds.Contains(g.StudentId.Value) ||
            g.DisciplineId.HasValue && disciplineIds.Contains(g.DisciplineId.Value));

        RemoveRangeFromContextAndCollection(_db.Teachers, Teachers, t => t.DepartmentId == department.Id);
        RemoveRangeFromContextAndCollection(_db.Students, Students, s => s.DepartmentId == department.Id);
        RemoveRangeFromContextAndCollection(_db.Disciplines, Disciplines, d => d.DepartmentId == department.Id);

        _db.Departments.Remove(department);
        Departments.Remove(department);
    }

    private void DeleteGradeSheets(Func<GradeSheet, bool> predicate)
    {
        RemoveRangeFromContextAndCollection(_db.GradeSheets, GradeSheets, predicate);
    }

    private static void RemoveRangeFromContextAndCollection<T>(
        DbSet<T> dbSet,
        ObservableCollection<T> collection,
        Func<T, bool> predicate) where T : class
    {
        var items = collection.Where(predicate).ToList();

        foreach (var item in items)
        {
            dbSet.Remove(item);
            collection.Remove(item);
        }
    }

    private static string GetFullExceptionMessage(Exception ex)
    {
        var message = new StringBuilder();

        while (ex != null)
        {
            message.AppendLine(ex.Message);
            ex = ex.InnerException!;
        }

        return message.ToString();
    }

    private void LoadReport()
    {
        try
        {
            var rows = _db.GradeSheets
                .Include(g => g.Student)
                .ThenInclude(s => s!.Department)
                .Include(g => g.Discipline)
                .Include(g => g.Teacher)
                .Select(g => new ReportRow
                {
                    Student = g.Student == null ? "" : g.Student.LastName + " " + g.Student.FirstName + " " + (g.Student.MiddleName ?? ""),
                    StudentDepartment = g.Student != null && g.Student.Department != null ? g.Student.Department.Name : "",
                    Discipline = g.Discipline != null ? g.Discipline.Name : "",
                    Teacher = g.Teacher == null ? "" : g.Teacher.LastName + " " + g.Teacher.FirstName + " " + (g.Teacher.MiddleName ?? ""),
                    Grade = g.Grade
                })
                .ToList();

            ReportRows = new ObservableCollection<ReportRow>(rows);
            OnPropertyChanged(nameof(ReportRows));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сформировать отчет:\n\n" + ex.Message);
        }
    }

    private void ExportReportToWord()
    {
        if (ReportRows.Count == 0)
        {
            LoadReport();
        }

        var dialog = new SaveFileDialog
        {
            Filter = "Word document (*.doc)|*.doc",
            FileName = "Отчет_успеваемость.doc"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        var html = new StringBuilder();
        html.AppendLine("<html><head><meta charset=\"utf-8\"></head><body>");
        html.AppendLine("<h2>Отчет по успеваемости студентов</h2>");
        html.AppendLine("<table border=\"1\" cellspacing=\"0\" cellpadding=\"5\">");
        html.AppendLine("<tr><th>Студент</th><th>Кафедра студента</th><th>Дисциплина</th><th>Преподаватель</th><th>Оценка</th></tr>");

        foreach (var row in ReportRows)
        {
            html.AppendLine("<tr>");
            html.AppendLine($"<td>{WebUtility.HtmlEncode(row.Student)}</td>");
            html.AppendLine($"<td>{WebUtility.HtmlEncode(row.StudentDepartment)}</td>");
            html.AppendLine($"<td>{WebUtility.HtmlEncode(row.Discipline)}</td>");
            html.AppendLine($"<td>{WebUtility.HtmlEncode(row.Teacher)}</td>");
            html.AppendLine($"<td>{row.Grade}</td>");
            html.AppendLine("</tr>");
        }

        html.AppendLine("</table></body></html>");
        File.WriteAllText(dialog.FileName, html.ToString(), Encoding.UTF8);
        MessageBox.Show("Отчет сохранен.");
    }
}
