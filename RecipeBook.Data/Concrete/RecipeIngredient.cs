using System;

namespace RecipeBook.Data.Concrete;

public class RecipeIngredient
{
    public int RecipeId { get; set; }
    public int IngredientId { get; set; }

    public Recipe Recipe { get; set; } = null!;
    public Ingredient Ingredient { get; set; } = null!;
    public string Amount { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
