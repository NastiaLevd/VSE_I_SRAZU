using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PharmacyRazorPages.Pages;

public class DeleteCategoryModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteCategoryModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Category Category { get; set; } = new();

    public string ErrorMessage { get; set; } = "";

    public IActionResult OnGet(int id)
    {
        var category = _db.Categories.FirstOrDefault(c => c.Id == id);

        if (category == null)
        {
            return RedirectToPage("/Index");
        }

        Category = category;
        return Page();
    }

    public IActionResult OnPost()
    {
        var category = _db.Categories.FirstOrDefault(c => c.Id == Category.Id);

        if (category == null)
        {
            return RedirectToPage("/Index");
        }

        if (_db.Medicines.Any(m => m.CategoryId == category.Id))
        {
            Category = category;
            ErrorMessage = "Нельзя удалить категорию, потому что в ней есть лекарства.";
            return Page();
        }

        _db.Categories.Remove(category);
        _db.SaveChanges();

        return RedirectToPage("/Index");
    }
}
