using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 
namespace StudentPerformanceCodeFirst.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Faculty = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeadFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoomNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuildingNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeachersCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Disciplines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    HoursCount = table.Column<int>(type: "int", nullable: false),
                    FinalControlType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disciplines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Disciplines_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    BirthYear = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    BirthYear = table.Column<int>(type: "int", nullable: false),
                    EmploymentYear = table.Column<int>(type: "int", nullable: false),
                    Experience = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teachers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teachers_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GradeSheets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<int>(type: "int", nullable: false),
                    DisciplineId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Grade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeSheets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeSheets_Disciplines_DisciplineId",
                        column: x => x.DisciplineId,
                        principalTable: "Disciplines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeSheets_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeSheets_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "BuildingNumber", "Faculty", "HeadFullName", "Name", "Phone", "RoomNumber", "TeachersCount" },
                values: new object[,]
                {
                    { 1, "1", "ФИТ", "Иванов Сергей Петрович", "Кафедра информатики", "100-10-10", "301", 2 },
                    { 2, "2", "ФМ", "Петрова Анна Викторовна", "Кафедра математики", "200-20-20", "205", 1 }
                });

            migrationBuilder.InsertData(
                table: "Disciplines",
                columns: new[] { "Id", "DepartmentId", "FinalControlType", "HoursCount", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Экзамен", 72, "Базы данных" },
                    { 2, 1, "Экзамен", 108, "Программирование" },
                    { 3, 2, "Зачет", 90, "Высшая математика" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Address", "BirthYear", "City", "DepartmentId", "FirstName", "Gender", "LastName", "MiddleName", "Phone" },
                values: new object[,]
                {
                    { 1, "ул. Садовая, 1", 2004, "Москва", 1, "Екатерина", "Ж", "Орлова", "Ильинична", "900-01-01" },
                    { 2, "ул. Центральная, 2", 2003, "Москва", 1, "Илья", "М", "Волков", "Сергеевич", "900-02-02" },
                    { 3, "ул. Школьная, 3", 2004, "Москва", 1, "Дарья", "Ж", "Морозова", "Павловна", "900-03-03" },
                    { 4, "ул. Полевая, 4", 2003, "Москва", 2, "Никита", "М", "Крылов", "Олегович", "900-04-04" },
                    { 5, "ул. Новая, 5", 2004, "Москва", 2, "Анна", "Ж", "Лебедева", "Владимировна", "900-05-05" }
                });

            migrationBuilder.InsertData(
                table: "Teachers",
                columns: new[] { "Id", "Address", "BirthYear", "City", "DepartmentId", "EmploymentYear", "Experience", "FirstName", "Gender", "LastName", "MiddleName", "Phone", "Position" },
                values: new object[,]
                {
                    { 1, "ул. Ленина, 10", 1980, "Москва", 1, 2005, 19, "Алексей", "М", "Смирнов", "Игоревич", "111-11-11", "Доцент" },
                    { 2, "ул. Мира, 15", 1985, "Москва", 1, 2010, 14, "Мария", "Ж", "Кузнецова", "Олеговна", "222-22-22", "Старший преподаватель" },
                    { 3, "ул. Гагарина, 7", 1978, "Москва", 2, 2001, 23, "Дмитрий", "М", "Соколов", "Андреевич", "333-33-33", "Профессор" }
                });

            migrationBuilder.InsertData(
                table: "GradeSheets",
                columns: new[] { "Id", "DisciplineId", "Grade", "StudentId", "TeacherId" },
                values: new object[,]
                {
                    { 1, 1, 5, 1, 1 },
                    { 2, 1, 4, 2, 1 },
                    { 3, 2, 5, 3, 2 },
                    { 4, 3, 4, 4, 3 },
                    { 5, 3, 5, 5, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Disciplines_DepartmentId",
                table: "Disciplines",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeSheets_DisciplineId",
                table: "GradeSheets",
                column: "DisciplineId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeSheets_StudentId",
                table: "GradeSheets",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeSheets_TeacherId",
                table: "GradeSheets",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentId",
                table: "Students",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_DepartmentId",
                table: "Teachers",
                column: "DepartmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GradeSheets");

            migrationBuilder.DropTable(
                name: "Disciplines");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Teachers");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
