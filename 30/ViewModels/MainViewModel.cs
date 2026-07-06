using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using StudentPerformanceCodeFirst.Data;
using StudentPerformanceCodeFirst.Models;
using StudentPerformanceCodeFirst.Services;
using StudentPerformanceCodeFirst.Views;

namespace StudentPerformanceCodeFirst.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private AppDbContext _context = new();

    private Department? _selectedDepartment;
    private Teacher? _selectedTeacher;
    private Student? _selectedStudent;
    private Discipline? _selectedDiscipline;
    private GradeSheet? _selectedGradeSheet;

    public ObservableCollection<Department> Departments { get; set; } = new();
    public ObservableCollection<Teacher> Teachers { get; set; } = new();
    public ObservableCollection<Student> Students { get; set; } = new();
    public ObservableCollection<Discipline> Disciplines { get; set; } = new();
    public ObservableCollection<GradeSheet> GradeSheets { get; set; } = new();
    public ObservableCollection<ReportRow> ReportRows { get; set; } = new();

    public Department? SelectedDepartment
    {
        get => _selectedDepartment;
        set { _selectedDepartment = value; OnPropertyChanged(); }
    }

    public Teacher? SelectedTeacher
    {
        get => _selectedTeacher;
        set { _selectedTeacher = value; OnPropertyChanged(); }
    }

    public Student? SelectedStudent
    {
        get => _selectedStudent;
        set { _selectedStudent = value; OnPropertyChanged(); }
    }

    public Discipline? SelectedDiscipline
    {
        get => _selectedDiscipline;
        set { _selectedDiscipline = value; OnPropertyChanged(); }
    }

    public GradeSheet? SelectedGradeSheet
    {
        get => _selectedGradeSheet;
        set { _selectedGradeSheet = value; OnPropertyChanged(); }
    }

    public ICommand LoadCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand AddDepartmentCommand { get; }
    public ICommand DeleteDepartmentCommand { get; }
    public ICommand AddTeacherCommand { get; }
    public ICommand DeleteTeacherCommand { get; }
    public ICommand AddStudentCommand { get; }
    public ICommand DeleteStudentCommand { get; }
    public ICommand AddDisciplineCommand { get; }
    public ICommand DeleteDisciplineCommand { get; }
    public ICommand AddGradeSheetCommand { get; }
    public ICommand DeleteGradeSheetCommand { get; }
    public ICommand OpenSearchCommand { get; }
    public ICommand RefreshReportCommand { get; }
    public ICommand ExportWordReportCommand { get; }

    public MainViewModel()
    {
        LoadCommand = new RelayCommand(_ => LoadData());
        SaveCommand = new RelayCommand(_ => SaveData());

        AddDepartmentCommand = new RelayCommand(_ => AddDepartment());
        DeleteDepartmentCommand = new RelayCommand(_ => DeleteEntity(SelectedDepartment));
        AddTeacherCommand = new RelayCommand(_ => AddTeacher());
        DeleteTeacherCommand = new RelayCommand(_ => DeleteEntity(SelectedTeacher));
        AddStudentCommand = new RelayCommand(_ => AddStudent());
        DeleteStudentCommand = new RelayCommand(_ => DeleteEntity(SelectedStudent));
        AddDisciplineCommand = new RelayCommand(_ => AddDiscipline());
        DeleteDisciplineCommand = new RelayCommand(_ => DeleteEntity(SelectedDiscipline));
        AddGradeSheetCommand = new RelayCommand(_ => AddGradeSheet());
        DeleteGradeSheetCommand = new RelayCommand(_ => DeleteEntity(SelectedGradeSheet));

        OpenSearchCommand = new RelayCommand(_ => new SearchEditWindow().ShowDialog());
        RefreshReportCommand = new RelayCommand(_ => LoadReport());
        ExportWordReportCommand = new RelayCommand(_ => ExportWordReport());
    }

    public void LoadData()
    {
        try
        {
            _context.Dispose();
            _context = new AppDbContext();

            _context.Database.Migrate();

            Departments = new ObservableCollection<Department>(_context.Departments.ToList());
            Teachers = new ObservableCollection<Teacher>(_context.Teachers.ToList());
            Students = new ObservableCollection<Student>(_context.Students.ToList());
            Disciplines = new ObservableCollection<Discipline>(_context.Disciplines.ToList());
            GradeSheets = new ObservableCollection<GradeSheet>(_context.GradeSheets.ToList());

            OnPropertyChanged(nameof(Departments));
            OnPropertyChanged(nameof(Teachers));
            OnPropertyChanged(nameof(Students));
            OnPropertyChanged(nameof(Disciplines));
            OnPropertyChanged(nameof(GradeSheets));

            LoadReport();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось загрузить данные. Проверьте LocalDB и выполните команды Add-Migration InitialCreate и Update-Database.\n\n" + ex.Message,
                "Ошибка загрузки",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void SaveData()
    {
        try
        {
            var validationMessage = ValidateForeignKeys();
            if (validationMessage != null)
            {
                MessageBox.Show(validationMessage, "Проверьте внешние ключи", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _context.SaveChanges();
            LoadData();
            MessageBox.Show("Данные сохранены.", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(GetFullExceptionMessage(ex), "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private string? ValidateForeignKeys()
    {
        var departmentIds = Departments.Where(d => d.Id > 0).Select(d => d.Id).ToHashSet();
        var teacherIds = Teachers.Where(t => t.Id > 0).Select(t => t.Id).ToHashSet();
        var studentIds = Students.Where(s => s.Id > 0).Select(s => s.Id).ToHashSet();
        var disciplineIds = Disciplines.Where(d => d.Id > 0).Select(d => d.Id).ToHashSet();

        var message = new StringBuilder();

        var wrongTeachers = Teachers
            .Where(t => t.DepartmentId <= 0 || !departmentIds.Contains(t.DepartmentId))
            .Select(t => $"{t.LastName} {t.FirstName}: DepartmentId = {t.DepartmentId}");

        var wrongStudents = Students
            .Where(s => s.DepartmentId <= 0 || !departmentIds.Contains(s.DepartmentId))
            .Select(s => $"{s.LastName} {s.FirstName}: DepartmentId = {s.DepartmentId}");

        var wrongDisciplines = Disciplines
            .Where(d => d.DepartmentId <= 0 || !departmentIds.Contains(d.DepartmentId))
            .Select(d => $"{d.Name}: DepartmentId = {d.DepartmentId}");

        var wrongGradeSheets = GradeSheets
            .Where(g =>
                g.TeacherId <= 0 || !teacherIds.Contains(g.TeacherId) ||
                g.StudentId <= 0 || !studentIds.Contains(g.StudentId) ||
                g.DisciplineId <= 0 || !disciplineIds.Contains(g.DisciplineId))
            .Select(g => $"Id = {g.Id}: TeacherId = {g.TeacherId}, StudentId = {g.StudentId}, DisciplineId = {g.DisciplineId}");

        AppendValidationBlock(message, "У преподавателей указана несуществующая кафедра:", wrongTeachers);
        AppendValidationBlock(message, "У студентов указана несуществующая кафедра:", wrongStudents);
        AppendValidationBlock(message, "У дисциплин указана несуществующая кафедра:", wrongDisciplines);
        AppendValidationBlock(message, "В ведомостях указаны несуществующие связанные записи:", wrongGradeSheets);

        if (message.Length == 0)
        {
            return null;
        }

        message.AppendLine();
        message.AppendLine("Допустимые DepartmentId: " + string.Join(", ", departmentIds));
        message.AppendLine("Сначала создайте/сохраните кафедру, затем укажите ее Id в связанных таблицах.");

        return message.ToString();
    }

    private static void AppendValidationBlock(StringBuilder message, string title, IEnumerable<string> rows)
    {
        var rowList = rows.ToList();
        if (rowList.Count == 0)
        {
            return;
        }

        message.AppendLine(title);
        foreach (var row in rowList)
        {
            message.AppendLine("- " + row);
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

    private void AddDepartment()
    {
        var department = new Department
        {
            Name = "Новая кафедра",
            Faculty = "Факультет",
            HeadFullName = "ФИО заведующего",
            RoomNumber = "101",
            BuildingNumber = "1",
            Phone = "000-00-00",
            TeachersCount = 0
        };

        _context.Departments.Add(department);
        Departments.Add(department);
    }

    private void AddTeacher()
    {
        var teacher = new Teacher
        {
            LastName = "Фамилия",
            FirstName = "Имя",
            MiddleName = "Отчество",
            DepartmentId = 1,
            BirthYear = 1980,
            EmploymentYear = 2010,
            Experience = 10,
            Position = "Преподаватель",
            Gender = "М",
            Address = "Адрес",
            City = "Город",
            Phone = "000-00-00"
        };

        _context.Teachers.Add(teacher);
        Teachers.Add(teacher);
    }

    private void AddStudent()
    {
        var student = new Student
        {
            LastName = "Фамилия",
            FirstName = "Имя",
            MiddleName = "Отчество",
            DepartmentId = 1,
            BirthYear = 2004,
            Gender = "М",
            Address = "Адрес",
            City = "Город",
            Phone = "000-00-00"
        };

        _context.Students.Add(student);
        Students.Add(student);
    }

    private void AddDiscipline()
    {
        var discipline = new Discipline
        {
            Name = "Новая дисциплина",
            DepartmentId = 1,
            HoursCount = 72,
            FinalControlType = "Экзамен"
        };

        _context.Disciplines.Add(discipline);
        Disciplines.Add(discipline);
    }

    private void AddGradeSheet()
    {
        var gradeSheet = new GradeSheet
        {
            TeacherId = 1,
            DisciplineId = 1,
            StudentId = 1,
            Grade = 5
        };

        _context.GradeSheets.Add(gradeSheet);
        GradeSheets.Add(gradeSheet);
    }

    private void DeleteEntity<T>(T? entity) where T : class
    {
        if (entity == null)
        {
            MessageBox.Show("Выберите запись для удаления.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        switch (entity)
        {
            case Department department:
                DeleteDepartmentWithRelatedData(department);
                Departments.Remove(department);
                break;
            case Teacher teacher:
                DeleteGradeSheets(g => g.TeacherId == teacher.Id);
                _context.Teachers.Remove(teacher);
                Teachers.Remove(teacher);
                break;
            case Student student:
                DeleteGradeSheets(g => g.StudentId == student.Id);
                _context.Students.Remove(student);
                Students.Remove(student);
                break;
            case Discipline discipline:
                DeleteGradeSheets(g => g.DisciplineId == discipline.Id);
                _context.Disciplines.Remove(discipline);
                Disciplines.Remove(discipline);
                break;
            case GradeSheet gradeSheet:
                _context.GradeSheets.Remove(gradeSheet);
                GradeSheets.Remove(gradeSheet);
                break;
        }
    }

    private void DeleteDepartmentWithRelatedData(Department department)
    {
        var teacherIds = Teachers.Where(t => t.DepartmentId == department.Id).Select(t => t.Id).ToList();
        var studentIds = Students.Where(s => s.DepartmentId == department.Id).Select(s => s.Id).ToList();
        var disciplineIds = Disciplines.Where(d => d.DepartmentId == department.Id).Select(d => d.Id).ToList();

        DeleteGradeSheets(g =>
            teacherIds.Contains(g.TeacherId) ||
            studentIds.Contains(g.StudentId) ||
            disciplineIds.Contains(g.DisciplineId));

        RemoveRangeFromContextAndCollection(_context.Teachers, Teachers, t => t.DepartmentId == department.Id);
        RemoveRangeFromContextAndCollection(_context.Students, Students, s => s.DepartmentId == department.Id);
        RemoveRangeFromContextAndCollection(_context.Disciplines, Disciplines, d => d.DepartmentId == department.Id);

        _context.Departments.Remove(department);
    }

    private void DeleteGradeSheets(Func<GradeSheet, bool> predicate)
    {
        RemoveRangeFromContextAndCollection(_context.GradeSheets, GradeSheets, predicate);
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

    private void LoadReport()
    {
        var rows = _context.GradeSheets
            .Include(g => g.Student)
            .ThenInclude(s => s!.Department)
            .Include(g => g.Discipline)
            .Include(g => g.Teacher)
            .Select(g => new ReportRow
            {
                StudentFullName = g.Student!.LastName + " " + g.Student.FirstName + " " + g.Student.MiddleName,
                StudentDepartment = g.Student.Department!.Name,
                DisciplineName = g.Discipline!.Name,
                TeacherFullName = g.Teacher!.LastName + " " + g.Teacher.FirstName + " " + g.Teacher.MiddleName,
                Grade = g.Grade
            })
            .ToList();

        ReportRows = new ObservableCollection<ReportRow>(rows);
        OnPropertyChanged(nameof(ReportRows));
    }

    private void ExportWordReport()
    {
        LoadReport();

        var dialog = new SaveFileDialog
        {
            Title = "Сохранить отчет Word",
            Filter = "Word document (*.docx)|*.docx",
            FileName = "StudentPerformanceReport.docx"
        };

        if (dialog.ShowDialog() == true)
        {
            WordReportService.CreateReport(dialog.FileName, ReportRows);
            MessageBox.Show("Отчет Word создан.", "Отчет", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
