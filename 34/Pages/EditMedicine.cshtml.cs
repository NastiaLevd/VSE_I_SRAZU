using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PharmacyRazorPages.Pages;

public class EditMedicineModel : PageModel
{
    private readonly AppDbContext _db;

    public EditMedicineModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Medicine Medicine { get; set; } = new();

    public List<Category> Categories { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var medicine = _db.Medicines.FirstOrDefault(m => m.Id == id);

        if (medicine == null)
        {
            return RedirectToPage("/Index");
        }

        Medicine = medicine;
        Categories = _db.Categories.ToList();

        return Page();
    }

    public IActionResult OnPost()
    {
        var medicine = _db.Medicines.FirstOrDefault(m => m.Id == Medicine.Id);

        if (medicine == null)
        {
            return RedirectToPage("/Index");
        }

        medicine.Name = Medicine.Name;
        medicine.Price = Medicine.Price;
        medicine.Quantity = Medicine.Quantity;
        medicine.CategoryId = Medicine.CategoryId;

        _db.SaveChanges();

        return RedirectToPage("/Index");
    }
}
