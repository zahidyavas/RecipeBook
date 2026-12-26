using System;

namespace RecipeBook.Web.Models;

public class CategoryMenuItemViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
}
