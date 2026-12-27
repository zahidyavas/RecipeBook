using System;

namespace RecipeBook.Web.Models;

// Detay sayfasındaki tek bir malzeme satırı.
public class RecipeIngredientViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Amount { get; set; } = string.Empty;
}
