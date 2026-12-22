using System;

namespace RecipeBook.Data.Concrete;

public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public int PrepMinutes { get; set; }
    public int CookMinutes { get; set; }
    public int Servings { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<Category> Categories { get; set; } = new List<Category>();
    public Difficulty.DifficultyLevel Difficulty { get; set; }
}
