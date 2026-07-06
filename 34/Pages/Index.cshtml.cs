using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace PharmacyRazorPages.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Medicine> Medicines { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public List<Supplier> Suppliers { get; set; } = new();
    public List<Sale> Sales { get; set; } = new();

    public void OnGet()
    {
        Medicines = _db.Medicines.Include(m => m.Category).ToList();
        Categories = _db.Categories.ToList();
        Suppliers = _db.Suppliers.ToList();
        Sales = _db.Sales.Include(s => s.Medicine).ToList();
    }
}
