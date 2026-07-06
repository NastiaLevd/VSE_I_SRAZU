using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PharmacyRazorPages.Pages;

public class AddCategoryModel : PageModel
{
    private readonly AppDbContext _db;

    public AddCategoryModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Category Category { get; set; } = new();

    public List<Category> Categories { get; set; } = new();

    public void OnGet()
    {
        Categories = _db.Categories.ToList();
    }

    public IActionResult OnPost()
    {
        _db.Categories.Add(Category);
        _db.SaveChanges();

        return RedirectToPage("/Index");
    }
}
