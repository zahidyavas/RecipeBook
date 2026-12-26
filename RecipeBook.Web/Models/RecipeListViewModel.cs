using System;

namespace RecipeBook.Web.Models;

// Liste sayfasının (Views/Recipe/Index.cshtml) modeli. Bir View tek model alır, bu yüzden her şey burada toplanır.
public class RecipeListViewModel
{
    // Bu sayfada gösterilecek tarif kartları.
    public List<RecipeCardViewModel> Recipes { get; set; } = new List<RecipeCardViewModel>();
    // Sayfa numaraları için gereken bilgiler.
    public PageInfo PageInfo { get; set; } = new PageInfo();
    // Seçili kategorinin adı, sayfa başlığında görünür. Kategori seçilmediyse null.
    public string? CategoryName { get; set; }
    // Aranan kelime. Arama yapılmadıysa null.
    public string? Search { get; set; }
}
