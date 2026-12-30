using System;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Data.Abstract;

// Tariflerle ilgili metotların listesi. Kodları EFRecipeRepository içindedir.
public interface IRecipeRepository
{
    // İstenen sayfadaki tarifleri getirir.
    // category: kategorinin Url değeri, search: aranan kelime. İkisi de null olabilir, o zaman filtre uygulanmaz.
    // page: kaçıncı sayfa, pageSize: bir sayfada kaç tarif olduğu.
    List<Recipe> GetRecipes(string? category, string? search, int page, int pageSize);
    
    // Aynı filtreye uyan toplam tarif sayısını verir. Kaç sayfa olacağı bu sayıdan hesaplanır.
    int GetRecipesCount(string? category, string? search);
    
    // Adresteki parçaya göre tek tarif getirir, bulamazsa null döner. Detay sayfası kullanır.
    Recipe? GetByUrl(string url);

    // Id'ye göre tek tarif getirir, bulamazsa null döner. Düzenleme sayfası kullanır.
    Recipe? GetById(int id);

    // Yeni tarifi kaydeder. Url'yi tarifin adından kendisi üretir.
    void Create(Recipe recipe);

    // GetById ile getirilip değiştirilen tarifi kaydeder. Ad değiştiyse Url de yenilenir.
    void Update(Recipe recipe);

    // Tarifi siler. Malzemeler ve kategoriler silinmez, yalnızca bu tarifle bağları kalkar.
    void Delete(Recipe recipe);
}
