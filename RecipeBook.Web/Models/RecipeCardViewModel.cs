using System;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Web.Models;

public class RecipeCardViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int TotalMinutes { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new List<string>();
}
