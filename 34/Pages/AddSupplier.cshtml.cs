using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PharmacyRazorPages.Pages;

public class AddSupplierModel : PageModel
{
    private readonly AppDbContext _db;

    public AddSupplierModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Supplier Supplier { get; set; } = new();

    public List<Supplier> Suppliers { get; set; } = new();

    public void OnGet()
    {
        Suppliers = _db.Suppliers.ToList();
    }

    public IActionResult OnPost()
    {
        _db.Suppliers.Add(Supplier);
        _db.SaveChanges();

        return RedirectToPage("/Index");
    }
}
