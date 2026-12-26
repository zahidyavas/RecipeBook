using System;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Data.Abstract;

public interface IRecipeRepository
{
    List<Recipe> GetRecipes(string? category, string? search, int page, int pageSize);
    int GetRecipesCount(string? category, string? search);
}
