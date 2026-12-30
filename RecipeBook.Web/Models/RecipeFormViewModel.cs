using System;
using System.ComponentModel.DataAnnotations;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Web.Models;

public class RecipeFormViewModel
{
    [Required(ErrorMessage = "Tarif adı 3 ile 100 karakter arasında olmalıdır.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Tarif adı 3 ile 100 karakter arasında olmalıdır.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300, ErrorMessage = "Açıklama en fazla 300 karakter olabilir.")]
    public string? Description { get; set; }

    // int? : kutu boş bırakılınca kendi türkçe mesaj görünsün diye. int olsaydı İngilizce mesaj çıkacaktı.
    [Required(ErrorMessage = "Hazırlık süresi 1 ile 1440 dakika arasında olmalıdır.")]
    [Range(1, 1440, ErrorMessage = "Hazırlık süresi 1 ile 1440 dakika arasında olmalıdır.")]
    public int? PrepMinutes { get; set; }

    [Required(ErrorMessage = "Pişirme süresi 0 ile 1440 dakika arasında olmalıdır.")]
    [Range(0, 1440, ErrorMessage = "Pişirme süresi 0 ile 1440 dakika arasında olmalıdır.")]
    public int? CookMinutes { get; set; }

    [Required(ErrorMessage = "Porsiyon 1 ile 50 arasında olmalıdır.")]
    [Range(1, 50, ErrorMessage = "Porsiyon 1 ile 50 arasında olmalıdır.")]
    public int? Servings { get; set; }

    [Required(ErrorMessage = "Zorluk seçiniz.")]
    public Difficulty.DifficultyLevel? Difficulty { get; set; }

    [Required(ErrorMessage = "Yapılış adımlarını yazınız.")]
    [StringLength(5000, ErrorMessage = "Yapılış en fazla 5000 karakter olabilir.")]
    public string Instructions { get; set; } = string.Empty;

    // İşaretlenen kutuların Id'leri. MinLength(1): en az bir tane olmalı.
    [MinLength(1, ErrorMessage = "En az bir kategori seçiniz.")]
    public List<int> CategoryIds { get; set; } = new List<int>();

    // Malzeme satırları, formdaki sırayla.
    public List<IngredientRowViewModel> Ingredients { get; set; } = new List<IngredientRowViewModel>();

    // Formda gösterilecek bütün kategoriler. Formdan geri gelmez, controller her seferinde doldurur.
    public List<CategoryOptionViewModel> CategoryOptions { get; set; } = new List<CategoryOptionViewModel>();

    // Düzenlenen tarifin adresi, "Vazgeç" linki kullanır. Yeni tarifte boştur.
    public string? Url { get; set; }
}
