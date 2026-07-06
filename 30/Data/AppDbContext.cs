using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentPerformanceCodeFirst.Models;

namespace StudentPerformanceCodeFirst.Data;

public class AppDbContext : DbContext
{
    private const string DatabaseName = "StudentPerformanceCodeFirstDb";

    private static readonly string[] ServerNames =
    {
        "419-010",
        @".\SQLEXPRESS",
        @"(localdb)\MSSQLLocalDB"
    };

    public static string ConnectionString => BuildConnectionString(FindAvailableServer());

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<GradeSheet> GradeSheets => Set<GradeSheet>();

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }

    private static string FindAvailableServer()
    {
        var serverFromEnvironment = Environment.GetEnvironmentVariable("STUDENT_PERFORMANCE_SQL_SERVER");
        if (!string.IsNullOrWhiteSpace(serverFromEnvironment) && CanConnectToServer(serverFromEnvironment))
        {
            return serverFromEnvironment;
        }

        foreach (var serverName in ServerNames)
        {
            if (CanConnectToServer(serverName))
            {
                return serverName;
            }
        }

        return ServerNames[0];
    }

    private static bool CanConnectToServer(string serverName)
    {
        try
        {
            using var connection = new SqlConnection(BuildConnectionString(serverName, "master"));
            connection.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string BuildConnectionString(string serverName, string databaseName = DatabaseName)
    {
        return $"Server={serverName};Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=2;";
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>()
            .HasMany(d => d.Teachers)
            .WithOne(t => t.Department)
            .HasForeignKey(t => t.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Department>()
            .HasMany(d => d.Students)
            .WithOne(s => s.Department)
            .HasForeignKey(s => s.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Department>()
            .HasMany(d => d.Disciplines)
            .WithOne(d => d.Department)
            .HasForeignKey(d => d.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Teacher>()
            .HasMany(t => t.GradeSheets)
            .WithOne(g => g.Teacher)
            .HasForeignKey(g => g.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Student>()
            .HasMany(s => s.GradeSheets)
            .WithOne(g => g.Student)
            .HasForeignKey(g => g.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Discipline>()
            .HasMany(d => d.GradeSheets)
            .WithOne(g => g.Discipline)
            .HasForeignKey(g => g.DisciplineId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Кафедра информатики", Faculty = "ФИТ", HeadFullName = "Иванов Сергей Петрович", RoomNumber = "301", BuildingNumber = "1", Phone = "100-10-10", TeachersCount = 2 },
            new Department { Id = 2, Name = "Кафедра математики", Faculty = "ФМ", HeadFullName = "Петрова Анна Викторовна", RoomNumber = "205", BuildingNumber = "2", Phone = "200-20-20", TeachersCount = 1 });

        modelBuilder.Entity<Teacher>().HasData(
            new Teacher { Id = 1, LastName = "Смирнов", FirstName = "Алексей", MiddleName = "Игоревич", DepartmentId = 1, BirthYear = 1980, EmploymentYear = 2005, Experience = 19, Position = "Доцент", Gender = "М", Address = "ул. Ленина, 10", City = "Москва", Phone = "111-11-11" },
            new Teacher { Id = 2, LastName = "Кузнецова", FirstName = "Мария", MiddleName = "Олеговна", DepartmentId = 1, BirthYear = 1985, EmploymentYear = 2010, Experience = 14, Position = "Старший преподаватель", Gender = "Ж", Address = "ул. Мира, 15", City = "Москва", Phone = "222-22-22" },
            new Teacher { Id = 3, LastName = "Соколов", FirstName = "Дмитрий", MiddleName = "Андреевич", DepartmentId = 2, BirthYear = 1978, EmploymentYear = 2001, Experience = 23, Position = "Профессор", Gender = "М", Address = "ул. Гагарина, 7", City = "Москва", Phone = "333-33-33" });

        modelBuilder.Entity<Student>().HasData(
            new Student { Id = 1, LastName = "Орлова", FirstName = "Екатерина", MiddleName = "Ильинична", DepartmentId = 1, BirthYear = 2004, Gender = "Ж", Address = "ул. Садовая, 1", City = "Москва", Phone = "900-01-01" },
            new Student { Id = 2, LastName = "Волков", FirstName = "Илья", MiddleName = "Сергеевич", DepartmentId = 1, BirthYear = 2003, Gender = "М", Address = "ул. Центральная, 2", City = "Москва", Phone = "900-02-02" },
            new Student { Id = 3, LastName = "Морозова", FirstName = "Дарья", MiddleName = "Павловна", DepartmentId = 1, BirthYear = 2004, Gender = "Ж", Address = "ул. Школьная, 3", City = "Москва", Phone = "900-03-03" },
            new Student { Id = 4, LastName = "Крылов", FirstName = "Никита", MiddleName = "Олегович", DepartmentId = 2, BirthYear = 2003, Gender = "М", Address = "ул. Полевая, 4", City = "Москва", Phone = "900-04-04" },
            new Student { Id = 5, LastName = "Лебедева", FirstName = "Анна", MiddleName = "Владимировна", DepartmentId = 2, BirthYear = 2004, Gender = "Ж", Address = "ул. Новая, 5", City = "Москва", Phone = "900-05-05" });

        modelBuilder.Entity<Discipline>().HasData(
            new Discipline { Id = 1, Name = "Базы данных", DepartmentId = 1, HoursCount = 72, FinalControlType = "Экзамен" },
            new Discipline { Id = 2, Name = "Программирование", DepartmentId = 1, HoursCount = 108, FinalControlType = "Экзамен" },
            new Discipline { Id = 3, Name = "Высшая математика", DepartmentId = 2, HoursCount = 90, FinalControlType = "Зачет" });

        modelBuilder.Entity<GradeSheet>().HasData(
            new GradeSheet { Id = 1, TeacherId = 1, DisciplineId = 1, StudentId = 1, Grade = 5 },
            new GradeSheet { Id = 2, TeacherId = 1, DisciplineId = 1, StudentId = 2, Grade = 4 },
            new GradeSheet { Id = 3, TeacherId = 2, DisciplineId = 2, StudentId = 3, Grade = 5 },
            new GradeSheet { Id = 4, TeacherId = 3, DisciplineId = 3, StudentId = 4, Grade = 4 },
            new GradeSheet { Id = 5, TeacherId = 3, DisciplineId = 3, StudentId = 5, Grade = 5 });
    }
}
