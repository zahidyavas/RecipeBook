using System;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Web.Models;

// ViewModel: listedeki tek bir tarif kartında görünen bilgiler.
// Recipe entity'sinden farkı: yalnızca kartın ihtiyacı olan alanlar vardır (yapılış, porsiyon gibi alanlar yoktur).
public class RecipeCardViewModel
{
    // Tarifin adı.
    public string Name { get; set; } = string.Empty;
    // Tarifin adresteki adı. Detay sayfasının linkinde kullanılacak.
    public string Url { get; set; } = string.Empty;
    // Kısa açıklama, boş olabilir.
    public string? Description { get; set; }
    // Hazırlık + pişirme süresi. Controller hesaplar.
    public int TotalMinutes { get; set; }
    // Zorluğun adı: "Easy", "Medium" ya da "Hard".
    public string Difficulty { get; set; } = string.Empty;
    // Kategori adları. Kartın rengi ve simgesi ilk kategoriye göre seçilir.
    public List<string> Categories { get; set; } = new List<string>();
}
