using Microsoft.AspNetCore.Mvc;
using RecipeBook.Data.Abstract;
using RecipeBook.Web.Models;

namespace RecipeBook.Web.Controllers
{
    // Tarif sayfalarının isteklerini karşılar. Veriyi repository'den alır, View'a uygun modele çevirip gönderir.
    public class RecipeController : Controller
    {
        // Bir sayfada gösterilecek tarif sayısı. const: değeri değişmez.
        private const int PageSize = 6;

        // Veriye bu iki repository ile ulaşılır. Controller veritabanını doğrudan kullanmaz.
        private readonly IRecipeRepository _recipeRepository;
        private readonly ICategoryRepository _categoryRepository;
        // ASP.NET Core, Program.cs içindeki AddScoped satırlarına bakıp bu nesneleri buraya verir.
        public RecipeController(IRecipeRepository recipeRepository, ICategoryRepository categoryRepository)
        {
            _recipeRepository = recipeRepository;
            _categoryRepository = categoryRepository;
        }

        // Tarif listesi: /, /tarifler, /tarifler/corba, /tarifler?q=mercimek&page=2
        // category adresin içinden (/tarifler/corba), q ve page adresin sonundan (?q=...&page=...) gelir.
        // page = 1: adreste sayfa yazmıyorsa 1 kabul edilir.
        public IActionResult Index(string? category, string? q, int page = 1)
        {
            // 0 ya da eksi sayfa olmaz, ilk sayfaya yönlendirilir. Kategori ve arama yönlendirmede korunur.
            if(page < 1)
            {
                return RedirectToAction("Index", new { category, q,page = 1 });
            }

            // Sayfa başlığında görünecek kategori adı. Kategori seçilmediyse null kalır.
            string? categoryName = null;
            if(!string.IsNullOrEmpty(category))
            {
                // Adresteki kategori veritabanında var mı?
                var selectedCategory = _categoryRepository.GetByUrl(category);
                // Yoksa 404 (sayfa bulunamadı) döner, örneğin /tarifler/olmayan.
                if(selectedCategory == null)
                {
                    return NotFound();
                }
                categoryName = selectedCategory.Name;
            }
            // View'ın ihtiyacı olan her şey tek bir modelde toplanır.
            var model = new RecipeListViewModel {
                CategoryName = categoryName,
                // Aranan kelime View'a da gider, sayfa linkleri aramayı böyle korur.
                Search = q,
                Recipes = _recipeRepository.GetRecipes(category, q, page, PageSize)
                // Select: her tarifi (entity) kartta görünecek modele çevirir. View'a entity gönderilmez.
                .Select(r => new RecipeCardViewModel
                {
                    Name = r.Name,
                    Url = r.Url,
                    Description = r.Description,
                    // enum değerini metne çevirir: "Easy". Türkçe karşılığını View yazar.
                    Difficulty = r.Difficulty.ToString(),
                    // Kategorilerin yalnızca adları alınır.
                    Categories = r.Categories.Select(c => c.Name).ToList(),
                    // Toplam süre veritabanında yoktur, burada hesaplanır.
                    TotalMinutes = r.CookMinutes + r.PrepMinutes
                })
                .ToList(),
                // Alttaki sayfa numaraları için gereken bilgiler.
                PageInfo = new PageInfo
                {
                    CurrentPage = page,
                    // Listeyle aynı filtre verilir, yoksa sayfa sayısı yanlış çıkar.
                    TotalItems = _recipeRepository.GetRecipesCount(category, q),
                    PageSize = PageSize
                }
            };
            // Views/Recipe/Index.cshtml dosyasını bu modelle açar.
            return View(model);
        }

        public IActionResult Details(string url)
        {
            var recipe = _recipeRepository.GetByUrl(url);
            if(recipe == null)
            {
                return NotFound();
            }

            var model = new RecipeDetailViewModel
            {
                Name = recipe.Name,
                Description = recipe.Description,
                PrepMinutes = recipe.PrepMinutes,
                CookMinutes = recipe.CookMinutes,
                Servings = recipe.Servings,
                Difficulty = recipe.Difficulty.ToString(),
                Categories = recipe.Categories
                    .Select(c => new CategoryViewModel
                    {
                        Name = c.Name,
                        Url = c.Url
                    })
                    .ToList(),
                Ingredients = recipe.RecipeIngredients
                    .Select(i => new RecipeIngredientViewModel
                    {
                        Name = i.Ingredient.Name,
                        Amount = i.Amount
                    })
                    .ToList(),
                Steps = recipe.Instructions
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList()
            };
            return View(model);
        }
    }
}
