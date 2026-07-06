using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace PharmacyRazorPages.Pages;

public class AddSaleModel : PageModel
{
    private readonly AppDbContext _db;

    public AddSaleModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Sale Sale { get; set; } = new();

    public List<Medicine> Medicines { get; set; } = new();
    public List<Sale> Sales { get; set; } = new();
    public string ErrorMessage { get; set; } = "";

    public void OnGet()
    {
        LoadLists();
    }

    public IActionResult OnPost()
    {
        var medicine = _db.Medicines.FirstOrDefault(m => m.Id == Sale.MedicineId);

        if (medicine == null || medicine.Quantity < Sale.Count)
        {
            ErrorMessage = "Лекарства не хватает на складе.";
            LoadLists();
            return Page();
        }

        medicine.Quantity -= Sale.Count;
        Sale.Date = DateTime.Now;

        _db.Sales.Add(Sale);
        _db.SaveChanges();

        return RedirectToPage("/Index");
    }

    private void LoadLists()
    {
        Medicines = _db.Medicines.ToList();
        Sales = _db.Sales.Include(s => s.Medicine).ToList();
    }
}
