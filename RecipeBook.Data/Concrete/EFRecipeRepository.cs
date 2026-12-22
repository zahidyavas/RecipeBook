using System;
using Microsoft.EntityFrameworkCore;
using RecipeBook.Data.Abstract;

namespace RecipeBook.Data.Concrete;

public class EFRecipeRepository : IRecipeRepository
{
    private readonly RecipeDbContext _context;
    public EFRecipeRepository(RecipeDbContext context)
    {
        _context = context;
    }

    public List<Recipe> GetRecipes(int page, int pageSize)
    {
        return _context.Recipes
            .Include(r => r.Categories)
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public int GetRecipesCount()
    {
        return _context.Recipes.Count();
    }
}
