using System;

namespace RecipeBook.Data.Concrete;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
