using System;

namespace RecipeBook.Web.Models;

// Detay sayfasının modeli.
public class RecipeDetailViewModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PrepMinutes { get; set; }
    public int CookMinutes { get; set; }
    // Saklanmaz, her okunduğunda hesaplanır.
    public int TotalMinutes => PrepMinutes + CookMinutes;
    public int Servings { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public List<CategoryViewModel> Categories { get; set; } = new List<CategoryViewModel>();
    public List<RecipeIngredientViewModel> Ingredients { get; set; } = new List<RecipeIngredientViewModel>();
    // Yapılış metninin satırlara bölünmüş hâli, her eleman bir adımdır.
    public List<string> Steps { get; set; } = new List<string>();
}
