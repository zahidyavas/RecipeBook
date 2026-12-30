using System;
using Microsoft.EntityFrameworkCore;
using RecipeBook.Data.Abstract;
using RecipeBook.Data.Helpers;
namespace RecipeBook.Data.Concrete;

// IRecipeRepository içindeki metotların EF Core ile yazılmış hâli. Tarif sorgularının hepsi buradadır.
public class EFRecipeRepository : IRecipeRepository
{
    // Veritabanına bu nesneyle ulaşılır.
    private readonly RecipeDbContext _context;
    // RecipeDbContext'i ASP.NET Core verir (dependency injection).
    public EFRecipeRepository(RecipeDbContext context)
    {
        _context = context;
    }

    // Bir sayfada gösterilecek tarifleri getirir.
    public List<Recipe> GetRecipes(string? category, string? search, int page, int pageSize)
    {
        // Önce kategori ve arama filtresi uygulanır.
        return FilterRecipes(category, search)
            // Include: tariflerin kategorilerini de yükler. Yazılmasaydı Categories listesi boş gelirdi.
            .Include(r => r.Categories)
            // En yeni tarif en üstte olur.
            .OrderByDescending(r => r.CreatedAt)
            // Tarihler eşitse Id'si büyük olan önce gelir. Böylece sıra her seferinde aynı kalır.
            .ThenByDescending(r => r.Id)
            // Skip: önceki sayfaların tariflerini atlar. 2. sayfa için (2 - 1) * 6 = 6 tarif atlanır.
            .Skip((page - 1) * pageSize)
            // Take: kalanlardan yalnızca bir sayfalık tarif alır.
            .Take(pageSize)
            // Sorgu veritabanına burada gider. Üstteki satırlar yalnızca sorguyu hazırlar.
            .ToList();
    }

    // Filtreye uyan toplam tarif sayısı.
    public int GetRecipesCount(string? category, string? search)
    {
        // Count: tarifleri getirmez, veritabanına yalnızca saydırır.
        return FilterRecipes(category, search).Count();
    }
    
    public Recipe? GetByUrl(string url)
    {
        return RecipesWithDetails().FirstOrDefault(r => r.Url == url);
    }

    public Recipe? GetById(int id)
    {
        return RecipesWithDetails().FirstOrDefault(r => r.Id == id);
    }

    // Tarifleri kategorileri ve malzemeleriyle birlikte getiren ortak sorgu.
    private IQueryable<Recipe> RecipesWithDetails()
    {
        return _context.Recipes
            .Include(r => r.Categories)
            // Malzeme satırları SortOrder sırasıyla gelir.
            .Include(r => r.RecipeIngredients.OrderBy(ri => ri.SortOrder))
                // ThenInclude: her satırın bağlı olduğu malzemeyi (adını) de yükler.
                .ThenInclude(ri => ri.Ingredient)
            // Kategoriler ve malzemeler ayrı sorgularla çekilir, satırlar birbiriyle çarpılmaz.
            .AsSplitQuery();
    }

    // Ortak filtre. Liste ve sayı aynı filtreyi kullansın diye tek yerdedir.
    // private: yalnızca bu sınıfın içinden çağrılabilir.
    // IQueryable: henüz çalışmamış sorgudur, üstüne yeni koşullar eklenebilir.
    private IQueryable<Recipe> FilterRecipes(string? category, string? search)
    {
        // Başlangıçta filtre yok, bütün tarifler.
        IQueryable<Recipe> query = _context.Recipes;

        // Kategori seçildiyse sorguya kategori koşulu eklenir.
        if(!string.IsNullOrEmpty(category))
        {
            // Bir tarifin birden çok kategorisi olabilir. Any: "içlerinden herhangi biri bu mu?" diye sorar.
            query = query.Where(r => r.Categories.Any(c => c.Url == category));
        }

        // Arama yapıldıysa sorguya arama koşulu da eklenir. İki if ayrı olduğu için ikisi birlikte de çalışır.
        if(!string.IsNullOrEmpty(search))
        {
            // Aranan kelime Url biçimine çevrilir: "ÇORBA" -> "corba".
            string slug = SlugHelper.Create(search);
            // Contains: Url içinde bu parça geçen tarifler kalır.
            query = query.Where(r => r.Url.Contains(slug));
        }

        // Sorgu burada hâlâ çalışmadı. Çağıran metot ToList ya da Count ile çalıştırır.
        return query;
    }

    public void Create(Recipe recipe)
    {
        recipe.Url = CreateUniqueUrl(recipe);
        // Add yalnızca "bunu ekleyeceğim" der, veritabanına SaveChanges yazar.
        _context.Recipes.Add(recipe);
        _context.SaveChanges();
    }

    public void Update(Recipe recipe)
    {
        recipe.Url = CreateUniqueUrl(recipe);
        // Tarif bu context'ten geldiği için EF Core neyin değiştiğini bilir, yalnızca onları yazar.
        _context.SaveChanges();
    }

    public void Delete(Recipe recipe)
    {
        // Remove yalnızca "bunu sileceğim" der, veritabanından SaveChanges siler.
        _context.Recipes.Remove(recipe);
        _context.SaveChanges();
    }
    // Addan adres üretir. Adres doluysa sonuna numara ekler: mercimek-corbasi, mercimek-corbasi-2...
    private string CreateUniqueUrl(Recipe recipe)
    {
        string baseUrl = SlugHelper.Create(recipe.Name);
        string url = baseUrl;
        int number = 2;

        // Bu adreste başka bir tarif olduğu sürece bir sonraki numarayı dener.
        // r.Id != recipe.Id: tarifin kendi adresi dolu sayılmaz.
        while (_context.Recipes.Any(r => r.Url == url && r.Id != recipe.Id))
        {
            url = $"{baseUrl}-{number}";
            number++;
        }

        return url;
    }
}
