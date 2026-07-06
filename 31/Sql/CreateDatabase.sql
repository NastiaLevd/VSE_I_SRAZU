USE master;
GO

IF DB_ID(N'StudentPerformanceDatabaseFirstDb') IS NOT NULL
BEGIN
    ALTER DATABASE StudentPerformanceDatabaseFirstDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE StudentPerformanceDatabaseFirstDb;
END
GO

CREATE DATABASE StudentPerformanceDatabaseFirstDb;
GO

USE StudentPerformanceDatabaseFirstDb;
GO

CREATE TABLE Departments
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
    Name nvarchar(100) NOT NULL,
    Faculty nvarchar(100) NULL,
    HeadFullName nvarchar(150) NULL,
    RoomNumber nvarchar(20) NULL,
    BuildingNumber nvarchar(20) NULL,
    Phone nvarchar(30) NULL,
    TeachersCount int NULL
);
GO

CREATE TABLE Teachers
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Teachers PRIMARY KEY,
    LastName nvarchar(100) NOT NULL,
    FirstName nvarchar(100) NOT NULL,
    MiddleName nvarchar(100) NULL,
    DepartmentId int NULL,
    BirthYear int NULL,
    EmploymentYear int NULL,
    Experience int NULL,
    Position nvarchar(100) NULL,
    Gender nvarchar(20) NULL,
    Address nvarchar(200) NULL,
    City nvarchar(100) NULL,
    Phone nvarchar(30) NULL,
    CONSTRAINT FK_Teachers_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
);
GO

CREATE TABLE Students
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Students PRIMARY KEY,
    LastName nvarchar(100) NOT NULL,
    FirstName nvarchar(100) NOT NULL,
    MiddleName nvarchar(100) NULL,
    DepartmentId int NULL,
    BirthYear int NULL,
    Gender nvarchar(20) NULL,
    Address nvarchar(200) NULL,
    City nvarchar(100) NULL,
    Phone nvarchar(30) NULL,
    CONSTRAINT FK_Students_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
);
GO

CREATE TABLE Disciplines
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Disciplines PRIMARY KEY,
    Name nvarchar(150) NOT NULL,
    DepartmentId int NULL,
    HoursCount int NULL,
    FinalControlType nvarchar(100) NULL,
    CONSTRAINT FK_Disciplines_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
);
GO

CREATE TABLE GradeSheets
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_GradeSheets PRIMARY KEY,
    TeacherId int NULL,
    DisciplineId int NULL,
    StudentId int NULL,
    Grade int NULL,
    CONSTRAINT FK_GradeSheets_Teachers FOREIGN KEY (TeacherId) REFERENCES Teachers(Id),
    CONSTRAINT FK_GradeSheets_Disciplines FOREIGN KEY (DisciplineId) REFERENCES Disciplines(Id),
    CONSTRAINT FK_GradeSheets_Students FOREIGN KEY (StudentId) REFERENCES Students(Id)
);
GO

INSERT INTO Departments (Name, Faculty, HeadFullName, RoomNumber, BuildingNumber, Phone, TeachersCount)
VALUES
(N'Кафедра информационных систем', N'Факультет компьютерных наук', N'Иванов Сергей Петрович', N'301', N'1', N'+7 (495) 111-11-11', 2),
(N'Кафедра прикладной математики', N'Факультет компьютерных наук', N'Петрова Анна Викторовна', N'215', N'2', N'+7 (495) 222-22-22', 1);
GO

INSERT INTO Teachers (LastName, FirstName, MiddleName, DepartmentId, BirthYear, EmploymentYear, Experience, Position, Gender, Address, City, Phone)
VALUES
(N'Смирнов', N'Алексей', N'Игоревич', 1, 1980, 2008, 16, N'Доцент', N'Мужской', N'ул. Ленина, 10', N'Москва', N'+7 (916) 100-10-10'),
(N'Кузнецова', N'Марина', N'Олеговна', 1, 1975, 2001, 23, N'Профессор', N'Женский', N'ул. Садовая, 5', N'Москва', N'+7 (916) 200-20-20'),
(N'Васильев', N'Дмитрий', N'Сергеевич', 2, 1988, 2015, 9, N'Старший преподаватель', N'Мужской', N'пр. Мира, 12', N'Москва', N'+7 (916) 300-30-30');
GO

INSERT INTO Students (LastName, FirstName, MiddleName, DepartmentId, BirthYear, Gender, Address, City, Phone)
VALUES
(N'Соколов', N'Илья', N'Андреевич', 1, 2004, N'Мужской', N'ул. Пушкина, 1', N'Москва', N'+7 (999) 101-01-01'),
(N'Морозова', N'Елена', N'Павловна', 1, 2003, N'Женский', N'ул. Гагарина, 2', N'Москва', N'+7 (999) 102-02-02'),
(N'Новиков', N'Кирилл', N'Олегович', 1, 2004, N'Мужской', N'ул. Чехова, 3', N'Химки', N'+7 (999) 103-03-03'),
(N'Федорова', N'Ольга', N'Ильинична', 2, 2003, N'Женский', N'ул. Лесная, 4', N'Москва', N'+7 (999) 104-04-04'),
(N'Орлов', N'Максим', N'Романович', 2, 2004, N'Мужской', N'ул. Новая, 5', N'Мытищи', N'+7 (999) 105-05-05');
GO

INSERT INTO Disciplines (Name, DepartmentId, HoursCount, FinalControlType)
VALUES
(N'Базы данных', 1, 108, N'Экзамен'),
(N'Объектно-ориентированное программирование', 1, 90, N'Зачет'),
(N'Математический анализ', 2, 144, N'Экзамен');
GO

INSERT INTO GradeSheets (TeacherId, DisciplineId, StudentId, Grade)
VALUES
(1, 1, 1, 5),
(1, 1, 2, 4),
(1, 1, 3, 5),
(2, 2, 1, 4),
(2, 2, 2, 5),
(3, 3, 4, 5),
(3, 3, 5, 3),
(3, 3, 1, 4);
GO
