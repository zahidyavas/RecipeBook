using System;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Data.Abstract;

public interface IRecipeRepository
{
    List<Recipe> GetRecipes(int page, int pageSize);
    int GetRecipesCount();
}
