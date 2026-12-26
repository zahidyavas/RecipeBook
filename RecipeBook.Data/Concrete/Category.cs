using System;

namespace RecipeBook.Data.Concrete;

// Entity: veritabanındaki Categories tablosunun bir satırı. Her özellik bir sütundur.
public class Category
{
    // Birincil anahtar. EF Core "Id" adını görünce bunu kendiliğinden anlar.
    public int Id { get; set; }
    // Ekranda görünen ad, örneğin "Ana Yemek".
    // = string.Empty: başlangıç değeri boş metindir, böylece özellik null kalmaz.
    public string Name { get; set; } = string.Empty;
    // Adreste görünen ad, örneğin "ana-yemek" (/tarifler/ana-yemek).
    public string Url { get; set; } = string.Empty;
    // Bu kategorideki tarifler. Sütun değildir, EF Core'a iki tablo arasındaki ilişkiyi anlatır.
    public List<Recipe> Recipes { get; set; } = new List<Recipe>();
}
