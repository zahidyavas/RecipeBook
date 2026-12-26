using System;

namespace RecipeBook.Web.Models;

// Kategori menüsündeki tek bir satır.
public class CategoryMenuItemViewModel
{
    // Menüde görünen ad: "Çorba".
    public string Name { get; set; } = string.Empty;
    // Linkte kullanılan ad: "corba" (/tarifler/corba).
    public string Url { get; set; } = string.Empty;
    // Şu an bu kategori mi açık? true ise menüde renkli görünür.
    public bool IsSelected { get; set; }
}
