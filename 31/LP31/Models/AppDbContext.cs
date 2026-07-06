using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LP31.Models;

public partial class AppDbContext : DbContext
{
    private const string DatabaseName = "StudentPerformanceDatabaseFirstDb";
    private const string ServerOverrideVariable = "LP31_SQL_SERVER";

    private static readonly string[] ServerNames =
    {
        "419-010",
        @".\SQLEXPRESS",
        @"(localdb)\MSSQLLocalDB"
    };

    public static string ConnectionString => BuildConnectionString(FindAvailableServer(), DatabaseName);

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Discipline> Disciplines { get; set; }

    public virtual DbSet<GradeSheet> GradeSheets { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }

    public static void CreateDatabaseIfMissing()
    {
        var serverName = FindAvailableServer();

        if (DatabaseExists(serverName))
        {
            return;
        }

        var scriptPath = FindCreateDatabaseScript();
        var script = File.ReadAllText(scriptPath, Encoding.UTF8);

        using var connection = new SqlConnection(BuildConnectionString(serverName, "master"));
        connection.Open();

        foreach (var batch in SplitSqlBatches(script))
        {
            if (string.IsNullOrWhiteSpace(batch))
            {
                continue;
            }

            using var command = connection.CreateCommand();
            command.CommandText = batch;
            command.ExecuteNonQuery();
        }
    }

    private static string FindAvailableServer()
    {
        var serverFromEnvironment = Environment.GetEnvironmentVariable(ServerOverrideVariable);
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

        throw new InvalidOperationException(
            "Не удалось подключиться к SQL Server. Проверьте серверы: " +
            string.Join(", ", ServerNames) +
            $". Для ручного выбора сервера можно задать переменную {ServerOverrideVariable}.");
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

    private static bool DatabaseExists(string serverName)
    {
        using var connection = new SqlConnection(BuildConnectionString(serverName, "master"));
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE name = @databaseName";
        command.Parameters.AddWithValue("@databaseName", DatabaseName);

        return (int)command.ExecuteScalar()! > 0;
    }

    private static string BuildConnectionString(string serverName, string databaseName)
    {
        return $"Server={serverName};Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=2;";
    }

    private static string FindCreateDatabaseScript()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            var scriptPath = Path.Combine(directory.FullName, "Sql", "CreateDatabase.sql");
            if (File.Exists(scriptPath))
            {
                return scriptPath;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Не найден файл Sql\\CreateDatabase.sql.");
    }

    private static string[] SplitSqlBatches(string script)
    {
        var batches = new List<string>();
        var currentBatch = new StringBuilder();

        using var reader = new StringReader(script);
        string? line;

        while ((line = reader.ReadLine()) != null)
        {
            if (string.Equals(line.Trim(), "GO", StringComparison.OrdinalIgnoreCase))
            {
                batches.Add(currentBatch.ToString());
                currentBatch.Clear();
                continue;
            }

            currentBatch.AppendLine(line);
        }

        batches.Add(currentBatch.ToString());

        return batches.ToArray();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(e => e.BuildingNumber).HasMaxLength(20);
            entity.Property(e => e.Faculty).HasMaxLength(100);
            entity.Property(e => e.HeadFullName).HasMaxLength(150);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.RoomNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<Discipline>(entity =>
        {
            entity.Property(e => e.FinalControlType).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(150);

            entity.HasOne(d => d.Department).WithMany(p => p.Disciplines)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Disciplines_Departments");
        });

        modelBuilder.Entity<GradeSheet>(entity =>
        {
            entity.HasOne(d => d.Discipline).WithMany(p => p.GradeSheets)
                .HasForeignKey(d => d.DisciplineId)
                .HasConstraintName("FK_GradeSheets_Disciplines");

            entity.HasOne(d => d.Student).WithMany(p => p.GradeSheets)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_GradeSheets_Students");

            entity.HasOne(d => d.Teacher).WithMany(p => p.GradeSheets)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK_GradeSheets_Teachers");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.MiddleName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(30);

            entity.HasOne(d => d.Department).WithMany(p => p.Students)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Students_Departments");
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.MiddleName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.Position).HasMaxLength(100);

            entity.HasOne(d => d.Department).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Teachers_Departments");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
