using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PharmacyRazorPages.Pages;

public class EditSupplierModel : PageModel
{
    private readonly AppDbContext _db;

    public EditSupplierModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Supplier Supplier { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var supplier = _db.Suppliers.FirstOrDefault(s => s.Id == id);

        if (supplier == null)
        {
            return RedirectToPage("/Index");
        }

        Supplier = supplier;
        return Page();
    }

    public IActionResult OnPost()
    {
        var supplier = _db.Suppliers.FirstOrDefault(s => s.Id == Supplier.Id);

        if (supplier == null)
        {
            return RedirectToPage("/Index");
        }

        supplier.Name = Supplier.Name;
        supplier.Phone = Supplier.Phone;

        _db.SaveChanges();

        return RedirectToPage("/Index");
    }
}
