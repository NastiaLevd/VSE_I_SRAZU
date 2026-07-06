using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace PharmacyRazorPages.Pages;

public class DeleteMedicineModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteMedicineModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Medicine Medicine { get; set; } = new();

    public string ErrorMessage { get; set; } = "";

    public IActionResult OnGet(int id)
    {
        var medicine = _db.Medicines
            .Include(m => m.Category)
            .FirstOrDefault(m => m.Id == id);

        if (medicine == null)
        {
            return RedirectToPage("/Index");
        }

        Medicine = medicine;
        return Page();
    }

    public IActionResult OnPost()
    {
        var medicine = _db.Medicines
            .Include(m => m.Category)
            .FirstOrDefault(m => m.Id == Medicine.Id);

        if (medicine == null)
        {
            return RedirectToPage("/Index");
        }

        if (_db.Sales.Any(s => s.MedicineId == medicine.Id))
        {
            Medicine = medicine;
            ErrorMessage = "Нельзя удалить лекарство, потому что по нему уже есть продажи.";
            return Page();
        }

        _db.Medicines.Remove(medicine);
        _db.SaveChanges();

        return RedirectToPage("/Index");
    }
}
