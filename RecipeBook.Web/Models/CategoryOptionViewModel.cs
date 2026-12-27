using System;

namespace RecipeBook.Web.Models;

// Formdaki tek bir kategori kutucuğu.
public class CategoryOptionViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
