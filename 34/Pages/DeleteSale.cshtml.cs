using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace PharmacyRazorPages.Pages;

public class DeleteSaleModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteSaleModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Sale Sale { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        var sale = _db.Sales
            .Include(s => s.Medicine)
            .FirstOrDefault(s => s.Id == id);

        if (sale == null)
        {
            return RedirectToPage("/Index");
        }

        Sale = sale;
        return Page();
    }

    public IActionResult OnPost()
    {
        var sale = _db.Sales.FirstOrDefault(s => s.Id == Sale.Id);

        if (sale == null)
        {
            return RedirectToPage("/Index");
        }

        var medicine = _db.Medicines.FirstOrDefault(m => m.Id == sale.MedicineId);

        if (medicine != null)
        {
            medicine.Quantity += sale.Count;
        }

        _db.Sales.Remove(sale);
        _db.SaveChanges();

        return RedirectToPage("/Index");
    }
}
