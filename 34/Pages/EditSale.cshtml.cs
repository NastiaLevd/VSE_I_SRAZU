using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PharmacyRazorPages.Pages;

public class EditSaleModel : PageModel
{
    private readonly AppDbContext _db;

    public EditSaleModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Sale Sale { get; set; } = new();

    public List<Medicine> Medicines { get; set; } = new();
    public string ErrorMessage { get; set; } = "";

    public IActionResult OnGet(int id)
    {
        var sale = _db.Sales.FirstOrDefault(s => s.Id == id);

        if (sale == null)
        {
            return RedirectToPage("/Index");
        }

        Sale = sale;
        LoadMedicines();

        return Page();
    }

    public IActionResult OnPost()
    {
        var sale = _db.Sales.FirstOrDefault(s => s.Id == Sale.Id);

        if (sale == null)
        {
            return RedirectToPage("/Index");
        }

        var oldMedicine = _db.Medicines.FirstOrDefault(m => m.Id == sale.MedicineId);
        var newMedicine = _db.Medicines.FirstOrDefault(m => m.Id == Sale.MedicineId);

        if (oldMedicine != null)
        {
            oldMedicine.Quantity += sale.Count;
        }

        if (newMedicine == null || newMedicine.Quantity < Sale.Count)
        {
            if (oldMedicine != null)
            {
                oldMedicine.Quantity -= sale.Count;
            }

            ErrorMessage = "Лекарства не хватает на складе.";
            LoadMedicines();
            return Page();
        }

        newMedicine.Quantity -= Sale.Count;
        sale.MedicineId = Sale.MedicineId;
        sale.Count = Sale.Count;

        _db.SaveChanges();

        return RedirectToPage("/Index");
    }

    private void LoadMedicines()
    {
        Medicines = _db.Medicines.ToList();
    }
}
