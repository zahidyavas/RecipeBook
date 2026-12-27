using System;

namespace RecipeBook.Data.Concrete;

// Entity: veritabanındaki Recipes tablosunun bir satırı.
public class Recipe
{
    // Birincil anahtar.
    public int Id { get; set; }
    // Tarifin adı, örneğin "Mercimek Çorbası".
    public string Name { get; set; } = string.Empty;
    // Adın adres için sadeleşmiş hâli: "mercimek-corbasi". Arama da bu alanda yapılır.
    public string Url { get; set; } = string.Empty;
    // Kısa açıklama. string? olduğu için boş bırakılabilir, veritabanında NULL olabilir.
    public string? Description { get; set; }
    // Yapılış adımları. Her satır bir adımdır.
    public string Instructions { get; set; } = string.Empty;
    // Hazırlık süresi (dakika).
    public int PrepMinutes { get; set; }
    // Pişirme süresi (dakika). Salata gibi pişmeyen tariflerde 0 olur.
    public int CookMinutes { get; set; }
    // Kaç kişilik olduğu.
    public int Servings { get; set; }
    // Eklenme tarihi. Liste buna göre sıralanır.
    public DateTime CreatedAt { get; set; }
    // Tarifin kategorileri. Bir tarif birden çok kategoride, bir kategori birden çok tarifte olabilir (çoka çok ilişki).
    public List<Category> Categories { get; set; } = new List<Category>();
    // Zorluk: Easy, Medium ya da Hard.
    // enum, Difficulty sınıfının içinde olduğu için türün adı Difficulty.DifficultyLevel yazılır.
    public Difficulty.DifficultyLevel Difficulty { get; set; }
    // Tarifin malzemeleri, miktarları ve sıralarıyla birlikte.
    public List<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
