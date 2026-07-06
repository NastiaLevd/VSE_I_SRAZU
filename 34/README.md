# Учебный проект "Аптека"

Проект сделан на ASP.NET Core Razor Pages + Entity Framework Core + SQL Server.

## Как запустить через Visual Studio

1. Открыть файл `PharmacyRazorPages.sln`.
2. Выбрать профиль запуска `http`.
3. Нажать зеленую кнопку запуска.
4. При первом запуске база данных создается сама.

База данных называется:

```text
PharmacyRazorPagesDb
```

На этом компьютере она создается в:

```text
.\SQLEXPRESS
```

В SQL Server Object Explorer нужно обновить папку `Базы данных`, потом открыть:

```text
PharmacyRazorPagesDb -> Tables
```

## Program.cs

Главный файл запуска приложения.

Строки 5-6:

```csharp
var builder = WebApplication.CreateBuilder(args);
var connectionString = GetWorkingConnectionString(builder.Configuration);
```

Создается приложение и выбирается рабочая строка подключения к SQL Server.

Строки 8-10:

```csharp
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
```

Подключаются Razor Pages и Entity Framework Core. Здесь указывается, что база данных работает через SQL Server.

Строки 20-25:

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SeedData(db);
}
```

При запуске создается база данных, если ее еще нет. После этого добавляются начальные данные.

Строки 37-64:

```csharp
static string GetWorkingConnectionString(IConfiguration configuration)
```

Метод подбирает рабочее подключение к SQL Server. Он пробует несколько вариантов: `.\SQLEXPRESS`, `419-010`, `419-010\SQLEXPRESS`, LocalDB и другие.

Строки 66-84:

```csharp
static bool CanConnectToSqlServer(string connectionString)
```

Метод проверяет, можно ли подключиться к конкретному SQL Server.

Строки 86-116:

```csharp
static void SeedData(AppDbContext db)
```

Метод заполняет базу начальными данными: категории, поставщики, лекарства и продажи.

Строки 118-170:

```csharp
AddCategory(...)
AddSupplier(...)
AddMedicine(...)
AddSaleIfNeeded(...)
```

Вспомогательные методы для добавления начальных данных. Они не добавляют одинаковые записи повторно.

## appsettings.json

Файл с обычными настройками приложения.

Строка 3:

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=PharmacyRazorPagesDb;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"
```

Это основная строка подключения на этом компьютере.

Расшифровка:

- `Server=.\\SQLEXPRESS` - подключение к локальному SQL Server Express.
- `Database=PharmacyRazorPagesDb` - имя базы данных.
- `Trusted_Connection=True` - вход через текущего пользователя Windows.
- `TrustServerCertificate=True` - доверять сертификату SQL Server.
- `Connect Timeout=3` - ждать подключение 3 секунды.

## appsettings.Server419010.json

Файл настроек для сервера `419-010`.

Строка 3:

```json
"DefaultConnection": "Server=419-010;Database=PharmacyRazorPagesDb;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"
```

Если на сервере SQL Server называется `SQLEXPRESS`, строку можно заменить на:

```text
Server=419-010\SQLEXPRESS;Database=PharmacyRazorPagesDb;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3
```

## AppDbContext.cs

Файл, который связывает C# классы с таблицами базы данных.

Строки 11-14:

```csharp
public DbSet<Medicine> Medicines { get; set; }
public DbSet<Category> Categories { get; set; }
public DbSet<Supplier> Suppliers { get; set; }
public DbSet<Sale> Sales { get; set; }
```

Это будущие таблицы базы данных:

- `Medicines`
- `Categories`
- `Suppliers`
- `Sales`

Строки 18-20:

```csharp
modelBuilder.Entity<Medicine>()
    .Property(m => m.Price)
    .HasColumnType("decimal(18,2)");
```

Настройка поля `Price`, чтобы цена нормально хранилась в SQL Server.

Строки 22-26:

```csharp
modelBuilder.Entity<Medicine>()
    .HasOne(m => m.Category)
    .WithMany()
    .HasForeignKey(m => m.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);
```

Связь лекарства с категорией.

Строки 28-32:

```csharp
modelBuilder.Entity<Sale>()
    .HasOne(s => s.Medicine)
    .WithMany()
    .HasForeignKey(s => s.MedicineId)
    .OnDelete(DeleteBehavior.Restrict);
```

Связь продажи с лекарством.

## Классы сущностей

Эти файлы описывают таблицы базы данных.

`Medicine.cs` - лекарство:

```csharp
Id
Name
Price
Quantity
CategoryId
Category
```

`Category.cs` - категория:

```csharp
Id
Name
```

`Supplier.cs` - поставщик:

```csharp
Id
Name
Phone
```

`Sale.cs` - продажа:

```csharp
Id
MedicineId
Count
Date
Medicine
```

## Pages/Index.cshtml.cs

PageModel для главной страницы.

Строки 15-18:

```csharp
public List<Medicine> Medicines { get; set; } = new();
public List<Category> Categories { get; set; } = new();
public List<Supplier> Suppliers { get; set; } = new();
public List<Sale> Sales { get; set; } = new();
```

Списки, которые потом показываются на главной странице.

Строки 20-26:

```csharp
public void OnGet()
{
    Medicines = _db.Medicines.Include(m => m.Category).ToList();
    Categories = _db.Categories.ToList();
    Suppliers = _db.Suppliers.ToList();
    Sales = _db.Sales.Include(s => s.Medicine).ToList();
}
```

Когда открывается главная страница, из базы загружаются лекарства, категории, поставщики и продажи.

## Pages/Index.cshtml

HTML-разметка главной страницы.

Строки 10-13:

```html
<a class="btn btn-primary" asp-page="/AddMedicine">Добавить лекарство</a>
<a class="btn btn-primary" asp-page="/AddCategory">Добавить категорию</a>
<a class="btn btn-primary" asp-page="/AddSupplier">Добавить поставщика</a>
<a class="btn btn-primary" asp-page="/AddSale">Добавить продажу</a>
```

Кнопки перехода на страницы добавления.

Строки 30-43:

```csharp
@foreach (var medicine in Model.Medicines)
```

Вывод таблицы лекарств.

Строки 39-40:

```html
asp-page="/EditMedicine"
asp-page="/DeleteMedicine"
```

Кнопки редактирования и удаления лекарства.

Такая же логика ниже используется для категорий, поставщиков и продаж.

## Страницы добавления

`AddMedicine.cshtml` и `AddMedicine.cshtml.cs` - добавление лекарства.

Главная логика находится в методе:

```csharp
public IActionResult OnPost()
```

Он добавляет лекарство в базу и возвращает на главную страницу.

Такие же пары файлов есть для:

- `AddCategory`
- `AddSupplier`
- `AddSale`

В `AddSale.cshtml.cs` при продаже уменьшается остаток лекарства.

## Страницы редактирования

Редактирование сделано отдельными страницами:

- `EditMedicine.cshtml` и `EditMedicine.cshtml.cs`
- `EditCategory.cshtml` и `EditCategory.cshtml.cs`
- `EditSupplier.cshtml` и `EditSupplier.cshtml.cs`
- `EditSale.cshtml` и `EditSale.cshtml.cs`

Обычно там есть два метода:

```csharp
public IActionResult OnGet(int id)
```

Загружает запись по `id` и показывает форму.

```csharp
public IActionResult OnPost()
```

Сохраняет изменения в базе данных.

## Страницы удаления

Удаление сделано отдельными страницами:

- `DeleteMedicine.cshtml` и `DeleteMedicine.cshtml.cs`
- `DeleteCategory.cshtml` и `DeleteCategory.cshtml.cs`
- `DeleteSupplier.cshtml` и `DeleteSupplier.cshtml.cs`
- `DeleteSale.cshtml` и `DeleteSale.cshtml.cs`

Метод `OnGet(int id)` показывает страницу подтверждения.

Метод `OnPost()` удаляет запись из базы.

В удалении лекарства и категории есть простая защита:

- нельзя удалить лекарство, если по нему есть продажи;
- нельзя удалить категорию, если в ней есть лекарства.

## Как увидеть базу в SQL Server

В Visual Studio:

1. Открыть `View -> SQL Server Object Explorer`.
2. Подключиться к серверу:

```text
.\SQLEXPRESS
```

3. Обновить папку `Базы данных`.
4. Найти:

```text
PharmacyRazorPagesDb
```

5. Открыть:

```text
PharmacyRazorPagesDb -> Tables
```
