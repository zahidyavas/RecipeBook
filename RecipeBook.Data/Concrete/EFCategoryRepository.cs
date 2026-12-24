using System;
using RecipeBook.Data.Abstract;

namespace RecipeBook.Data.Concrete;

public class EFCategoryRepository : ICategoryRepository
{
    private readonly RecipeDbContext _context;
    public EFCategoryRepository(RecipeDbContext context)
    {
        _context = context;
    }

    public List<Category> GetAll()
    {
        return _context.Categories.OrderBy(c => c.Id).ToList();
    }

    public Category? GetByUrl(string url)
    {
        return _context.Categories.FirstOrDefault(c => c.Url == url);
    }
}
