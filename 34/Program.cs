using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using PharmacyRazorPages;

var builder = WebApplication.CreateBuilder(args);
var connectionString = GetWorkingConnectionString(builder.Configuration);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    SeedData(db);
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

static string GetWorkingConnectionString(IConfiguration configuration)
{
    var databaseName = "PharmacyRazorPagesDb";

    var connectionStrings = new List<string?>
    {
        configuration["PHARMACY_CONNECTION"],
        configuration.GetConnectionString("DefaultConnection"),
        $"Server=.\\SQLEXPRESS;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3",
        $"Server=localhost\\SQLEXPRESS;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3",
        $"Server=.;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3",
        $"Server=419-010\\SQLEXPRESS;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3",
        $"Server=419-010;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3",
        $"Server=(localdb)\\mssqllocaldb;Database={databaseName};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=3"
    };

    foreach (var connectionString in connectionStrings.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct())
    {
        if (CanConnectToSqlServer(connectionString!))
        {
            Console.WriteLine("SQL Server подключен:");
            Console.WriteLine(connectionString);
            return connectionString!;
        }
    }

    throw new Exception("Не удалось подключиться к SQL Server. Проверьте, что SQL Server запущен.");
}

static bool CanConnectToSqlServer(string connectionString)
{
    try
    {
        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master",
            ConnectTimeout = 3
        };

        using var connection = new SqlConnection(builder.ConnectionString);
        connection.Open();
        return true;
    }
    catch
    {
        return false;
    }
}

static void SeedData(AppDbContext db)
{
    AddCategory(db, "Обезболивающие");
    AddCategory(db, "Противовирусные");
    AddCategory(db, "Витамины");
    AddCategory(db, "Антибиотики");
    db.SaveChanges();

    AddSupplier(db, "ФармПоставка", "+375 29 111-11-11");
    AddSupplier(db, "МедСнаб", "+7 900 222-22-22");
    AddSupplier(db, "Здоровье", "+7 900 333-33-33");
    AddSupplier(db, "АптекаОпт", "+7 900 444-44-44");
    db.SaveChanges();

    var pain = db.Categories.First(c => c.Name == "Обезболивающие");
    var antiviral = db.Categories.First(c => c.Name == "Противовирусные");
    var vitamins = db.Categories.First(c => c.Name == "Витамины");
    var antibiotics = db.Categories.First(c => c.Name == "Антибиотики");

    AddMedicine(db, "Парацетамол", 80, 30, pain.Id);
    AddMedicine(db, "Кагоцел", 350, 20, antiviral.Id);
    AddMedicine(db, "Витамин C", 120, 40, vitamins.Id);
    AddMedicine(db, "Амоксициллин", 260, 15, antibiotics.Id);
    db.SaveChanges();

    AddSaleIfNeeded(db, "Парацетамол", 2, DateTime.Now.AddDays(-3));
    AddSaleIfNeeded(db, "Кагоцел", 1, DateTime.Now.AddDays(-2));
    AddSaleIfNeeded(db, "Витамин C", 3, DateTime.Now.AddDays(-1));
    AddSaleIfNeeded(db, "Амоксициллин", 1, DateTime.Now);
    db.SaveChanges();
}

static void AddCategory(AppDbContext db, string name)
{
    if (!db.Categories.Any(c => c.Name == name))
    {
        db.Categories.Add(new Category { Name = name });
    }
}

static void AddSupplier(AppDbContext db, string name, string phone)
{
    if (!db.Suppliers.Any(s => s.Name == name))
    {
        db.Suppliers.Add(new Supplier { Name = name, Phone = phone });
    }
}

static void AddMedicine(AppDbContext db, string name, decimal price, int quantity, int categoryId)
{
    if (!db.Medicines.Any(m => m.Name == name))
    {
        db.Medicines.Add(new Medicine
        {
            Name = name,
            Price = price,
            Quantity = quantity,
            CategoryId = categoryId
        });
    }
}

static void AddSaleIfNeeded(AppDbContext db, string medicineName, int count, DateTime date)
{
    if (db.Sales.Count() >= 4)
    {
        return;
    }

    var medicine = db.Medicines.FirstOrDefault(m => m.Name == medicineName);

    if (medicine == null || medicine.Quantity < count)
    {
        return;
    }

    medicine.Quantity -= count;

    db.Sales.Add(new Sale
    {
        MedicineId = medicine.Id,
        Count = count,
        Date = date
    });
}
