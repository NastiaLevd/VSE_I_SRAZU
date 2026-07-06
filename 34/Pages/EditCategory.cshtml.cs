using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PharmacyRazorPages.Pages;

public class EditCategoryModel : PageModel
{
    private readonly AppDbContext _db;

    public EditCategoryModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Category Category { get; set; } = new();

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

        category.Name = Category.Name;
        _db.SaveChanges();

        return RedirectToPage("/Index");
    }
}
