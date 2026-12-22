using System;

namespace RecipeBook.Data.Concrete;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public List<Recipe> Recipes { get; set; } = new List<Recipe>();
}
