using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace PharmacyRazorPages.Pages;

public class AddMedicineModel : PageModel
{
    private readonly AppDbContext _db;

    public AddMedicineModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Medicine Medicine { get; set; } = new();

    public List<Category> Categories { get; set; } = new();
    public List<Medicine> Medicines { get; set; } = new();

    public void OnGet()
    {
        LoadLists();
    }

    public IActionResult OnPost()
    {
        _db.Medicines.Add(Medicine);
        _db.SaveChanges();

        return RedirectToPage("/Index");
    }

    private void LoadLists()
    {
        Categories = _db.Categories.ToList();
        Medicines = _db.Medicines.Include(m => m.Category).ToList();
    }
}
