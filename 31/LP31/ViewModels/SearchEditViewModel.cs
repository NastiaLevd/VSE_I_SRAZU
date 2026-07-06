using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using LP31.Models;

namespace LP31.ViewModels;

public class SearchEditViewModel : ViewModelBase
{
    private readonly AppDbContext _db = new();
    private string _lastName = "";
    private Student? _selectedStudent;

    public string LastName
    {
        get => _lastName;
        set
        {
            _lastName = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<Student> FoundStudents { get; set; } = new();

    public Student? SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            _selectedStudent = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<Department> Departments { get; set; }

    public ICommand SearchCommand { get; }

    public ICommand SaveCommand { get; }

    public SearchEditViewModel()
    {
        AppDbContext.CreateDatabaseIfMissing();
        Departments = new ObservableCollection<Department>(_db.Departments.ToList());
        SearchCommand = new RelayCommand(_ => Search());
        SaveCommand = new RelayCommand(_ => Save());
        ShowAll();
    }

    private void Search()
    {
        try
        {
            var query = _db.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(LastName))
            {
                query = query.Where(s => s.LastName.Contains(LastName));
            }

            FoundStudents = new ObservableCollection<Student>(query.ToList());
            SelectedStudent = FoundStudents.FirstOrDefault();
            OnPropertyChanged(nameof(FoundStudents));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка поиска:\n\n" + ex.Message);
        }
    }

    private void ShowAll()
    {
        try
        {
            LastName = "";
            FoundStudents = new ObservableCollection<Student>(_db.Students.OrderBy(s => s.LastName).ToList());
            SelectedStudent = FoundStudents.FirstOrDefault();
            OnPropertyChanged(nameof(FoundStudents));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка загрузки студентов:\n\n" + ex.Message);
        }
    }

    private void Save()
    {
        try
        {
            _db.SaveChanges();
            MessageBox.Show("Данные студента сохранены.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка сохранения:\n\n" + ex.Message);
        }
    }
}
