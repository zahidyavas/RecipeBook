using System;

namespace RecipeBook.Web.Models;

// Detay sayfasındaki kategori linki.
public class CategoryViewModel 
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}
