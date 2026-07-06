using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceCodeFirst.Data;
using StudentPerformanceCodeFirst.Models;

namespace StudentPerformanceCodeFirst.ViewModels;

public class SearchEditViewModel : INotifyPropertyChanged
{
    private readonly AppDbContext _context = new();
    private string _lastNameSearch = string.Empty;
    private Student? _selectedStudent;

    public ObservableCollection<Student> FoundStudents { get; set; } = new();
    public ObservableCollection<Department> Departments { get; set; } = new();

    public string LastNameSearch
    {
        get => _lastNameSearch;
        set { _lastNameSearch = value; OnPropertyChanged(); }
    }

    public Student? SelectedStudent
    {
        get => _selectedStudent;
        set { _selectedStudent = value; OnPropertyChanged(); }
    }

    public ICommand SearchCommand { get; }
    public ICommand SaveCommand { get; }

    public SearchEditViewModel()
    {
        _context.Database.Migrate();
        Departments = new ObservableCollection<Department>(_context.Departments.ToList());
        SearchCommand = new RelayCommand(_ => Search());
        SaveCommand = new RelayCommand(_ => Save());
        ShowAll();
    }

    private void Search()
    {
        var students = _context.Students
            .Where(s => s.LastName.Contains(LastNameSearch))
            .ToList();

        FoundStudents = new ObservableCollection<Student>(students);
        SelectedStudent = FoundStudents.FirstOrDefault();
        OnPropertyChanged(nameof(FoundStudents));
    }

    private void ShowAll()
    {
        FoundStudents = new ObservableCollection<Student>(_context.Students.OrderBy(s => s.LastName).ToList());
        SelectedStudent = FoundStudents.FirstOrDefault();
        OnPropertyChanged(nameof(FoundStudents));
    }

    private void Save()
    {
        try
        {
            var departmentIds = _context.Departments.Select(d => d.Id).ToList();
            var wrongStudent = FoundStudents.FirstOrDefault(s => !departmentIds.Contains(s.DepartmentId));

            if (wrongStudent != null)
            {
                MessageBox.Show(
                    $"У студента {wrongStudent.LastName} {wrongStudent.FirstName} указан несуществующий DepartmentId = {wrongStudent.DepartmentId}.\nДопустимые DepartmentId: {string.Join(", ", departmentIds)}",
                    "Проверьте кафедру",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            _context.SaveChanges();
            MessageBox.Show("Изменения сохранены.", "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (System.Exception ex)
        {
            MessageBox.Show(GetFullExceptionMessage(ex), "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private static string GetFullExceptionMessage(System.Exception ex)
    {
        var message = new StringBuilder();

        while (ex != null)
        {
            message.AppendLine(ex.Message);
            ex = ex.InnerException!;
        }

        return message.ToString();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
