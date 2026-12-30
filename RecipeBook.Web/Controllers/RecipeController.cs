using Microsoft.AspNetCore.Mvc;
using RecipeBook.Data.Abstract;
using RecipeBook.Data.Helpers;
using RecipeBook.Data.Concrete;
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
        private readonly IIngredientRepository _ingredientRepository;
        // ASP.NET Core, Program.cs içindeki AddScoped satırlarına bakıp bu nesneleri buraya verir.
        public RecipeController(IRecipeRepository recipeRepository, ICategoryRepository categoryRepository, IIngredientRepository ingredientRepository)
        {
            _recipeRepository = recipeRepository;
            _categoryRepository = categoryRepository;
            _ingredientRepository = ingredientRepository;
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
                Id = recipe.Id,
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

        [HttpGet] // Tarifi ekleme formunu gösterir. /Recipe/Create adresiyle açılır.
        public IActionResult Create()
        {
            var form = new RecipeFormViewModel
            {
                // Form üç boş malzeme satırıyla açılır.
                Ingredients = new List<IngredientRowViewModel> { new(), new(), new() },
                CategoryOptions = GetCategoryOptions()
            };
            return View(form);
        }

        [HttpPost] // Form gönderildiğinde çalışır. Model binding: form alanlarını RecipeFormViewModel'e doldurur.
        [ValidateAntiForgeryToken]
        public IActionResult Create(RecipeFormViewModel form)
        {
            ValidateForm(form);

            // Hata varsa hiçbir şey kaydedilmez, form girilenlerle birlikte yeniden gösterilir.
            if(!ModelState.IsValid)
            {
                form.CategoryOptions = GetCategoryOptions();
                return View(form);
            }

            var recipe = new Recipe { CreatedAt = DateTime.Now };
            FillRecipe(recipe, form);
            _recipeRepository.Create(recipe);

            // TempData: bir sonraki sayfada bir kez okunur, sonra kaybolur.
            TempData["Message"] = "Tarif kaydedildi.";
            return RedirectToAction("Details", new { url = recipe.Url });
        }

        [HttpGet] // Düzenleme formunu dolu açar: /Recipe/Edit/5
        public IActionResult Edit(int id)
        {
            var recipe = _recipeRepository.GetById(id);
            if(recipe == null)
            {
                return NotFound();
            }

            var form = new RecipeFormViewModel
            {
                Name = recipe.Name,
                Description = recipe.Description,
                Instructions = recipe.Instructions,
                PrepMinutes = recipe.PrepMinutes,
                CookMinutes = recipe.CookMinutes,
                Servings = recipe.Servings,
                Difficulty = recipe.Difficulty,
                // Tarifin kategorileri formda işaretli gelir.
                CategoryIds = recipe.Categories.Select(c => c.Id).ToList(),
                Ingredients = recipe.RecipeIngredients
                    .Select(ri => new IngredientRowViewModel
                    {
                        Name = ri.Ingredient.Name,
                        Amount = ri.Amount
                    })
                    .ToList(),
                CategoryOptions = GetCategoryOptions(),
                Url = recipe.Url
            };
            return View(form);
        }

        [HttpPost] // id adresten, form ise gönderilen alanlardan gelir.
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, RecipeFormViewModel form)
        {
            var recipe = _recipeRepository.GetById(id);
            if(recipe == null)
            {
                return NotFound();
            }

            ValidateForm(form);

            if(!ModelState.IsValid)
            {
                form.CategoryOptions = GetCategoryOptions();
                form.Url = recipe.Url;
                return View(form);
            }

            // CreatedAt'e dokunulmaz, eklenme tarihi aynı kalır.
            FillRecipe(recipe, form);
            _recipeRepository.Update(recipe);

            TempData["Message"] = "Değişiklikler kaydedildi.";
            return RedirectToAction("Details", new { url = recipe.Url });
        }

        [HttpPost] // Yalnızca POST: /Recipe/Delete/5 adresini tarayıcıya yazmak tarifi silmez.
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var recipe = _recipeRepository.GetById(id);
            if(recipe == null)
            {
                return NotFound();
            }

            _recipeRepository.Delete(recipe);

            // Silinen tarifin sayfası artık yok, bu yüzden listeye dönülür.
            TempData["Message"] = "Tarif silindi.";
            return RedirectToAction("Index");
        }

        // Formdaki kutucuklar için bütün kategoriler.
        private List<CategoryOptionViewModel> GetCategoryOptions()
        {
            return _categoryRepository.GetAll()
                .Select(c => new CategoryOptionViewModel
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToList();
        }

        // Attribute'larla yazılamayan kontroller. Ekleme ve düzenleme birlikte kullanır.
        private void ValidateForm(RecipeFormViewModel form)
        {
            ValidateIngredients(form.Ingredients);

            // Ad yalnızca "!!!" gibi işaretlerden oluşuyorsa adres üretilemez.
            if(ModelState.IsValid && SlugHelper.Create(form.Name) == "")
            {
                ModelState.AddModelError("Name", "Tarif adında en az bir harf ya da rakam bulunmalıdır.");
            }
        }

        // Formdaki bilgileri tarife aktarır. Ekleme ve düzenleme birlikte kullanır.
        private void FillRecipe(Recipe recipe, RecipeFormViewModel form)
        {
            recipe.Name = form.Name.Trim();
            recipe.Description = form.Description;
            recipe.Instructions = form.Instructions;
            // .Value: int? içindeki sayıyı verir. Doğrulama geçtiği için boş olamaz.
            recipe.PrepMinutes = form.PrepMinutes!.Value;
            recipe.CookMinutes = form.CookMinutes!.Value;
            recipe.Servings = form.Servings!.Value;
            recipe.Difficulty = form.Difficulty!.Value;
            recipe.Categories = _categoryRepository.GetByIds(form.CategoryIds);
            recipe.RecipeIngredients = CreateRecipeIngredients(form.Ingredients);
        }
        // Malzeme satırlarını kontrol eder, her hatayı kendi satırının altına yazar.
        private void ValidateIngredients(List<IngredientRowViewModel> rows)
        {
            // All: satırların hepsi boş mu? Hiç satır yoksa da true döner.
            if(rows.All(r => r.IsEmpty))
            {
                ModelState.AddModelError("Ingredients", "En az bir malzeme giriniz.");
            }

            // HashSet: aynı değeri iki kez tutmayan liste.
            var names = new HashSet<string>();

            for(int i = 0; i < rows.Count; i++)
            {
                if(rows[i].IsEmpty)
                {
                    continue; // Boş satırı atla, sıradakine geç.
                }

                if(string.IsNullOrWhiteSpace(rows[i].Name))
                {
                    ModelState.AddModelError($"Ingredients[{i}].Name", "Malzeme adı zorunludur.");
                }
                // Add: değer zaten varsa eklemez ve false döner.
                else if(!names.Add(IngredientHelper.Normalize(rows[i].Name!)))
                {
                    ModelState.AddModelError($"Ingredients[{i}].Name", "Aynı malzeme iki kez girilemez.");
                }

                if(string.IsNullOrWhiteSpace(rows[i].Amount))
                {
                    ModelState.AddModelError($"Ingredients[{i}].Amount", "Miktar zorunludur.");
                }
            }
        }

        // Formdaki dolu satırları veritabanına kaydedilecek satırlara çevirir.
        private List<RecipeIngredient> CreateRecipeIngredients(List<IngredientRowViewModel> rows)
        {
            return rows
                .Where(r => !r.IsEmpty)
                // index: satırın sırası, 0'dan başlar.
                .Select((r, index) => new RecipeIngredient
                {
                    Ingredient = _ingredientRepository.GetOrCreate(r.Name!),
                    Amount = r.Amount!.Trim(),
                    SortOrder = index + 1
                })
                .ToList();
        }
    }
}
