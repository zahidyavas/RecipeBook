using System;
using Microsoft.EntityFrameworkCore;
using RecipeBook.Data.Abstract;
using RecipeBook.Data.Helpers;
namespace RecipeBook.Data.Concrete;

public class EFRecipeRepository : IRecipeRepository
{
    private readonly RecipeDbContext _context;
    public EFRecipeRepository(RecipeDbContext context)
    {
        _context = context;
    }

    public List<Recipe> GetRecipes(string? category, string? search, int page, int pageSize)
    {
        return FilterRecipes(category, search)
            .Include(r => r.Categories)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public int GetRecipesCount(string? category, string? search)
    {
        return FilterRecipes(category, search).Count();
    }

    private IQueryable<Recipe> FilterRecipes(string? category, string? search)
    {
        IQueryable<Recipe> query = _context.Recipes;

        if(!string.IsNullOrEmpty(category))
        {
            query = query.Where(r => r.Categories.Any(c => c.Url == category));
        }

        if(!string.IsNullOrEmpty(search))
        {
            string slug = SlugHelper.Create(search);
            query = query.Where(r => r.Url.Contains(slug));
        }

        return query;
    }
}
