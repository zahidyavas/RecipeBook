using Microsoft.AspNetCore.Mvc;
using RecipeBook.Data.Abstract;
using RecipeBook.Data.Concrete;
using RecipeBook.Web.Dtos;
using RecipeBook.Web.Models;

namespace RecipeBook.Web.Controllers.Api;

// Tarifleri sayfa olarak değil, JSON olarak verir. Yalnızca okur: ekleme, güncelleme ve silme yoktur.
// ControllerBase: Controller'ın View'sız hâli. API sayfa açmadığı için bu yeterlidir.
[ApiController]
[Route("api/recipes")] // Bu sınıftaki bütün adresler /api/recipes ile başlar.
public class RecipesController : ControllerBase
{
    // Liste sayfasıyla aynı sayıda tarif döner.
    private const int PageSize = 6;

    // Sayfaların kullandığı repository'lerin aynısı.
    private readonly IRecipeRepository _recipeRepository;
    private readonly ICategoryRepository _categoryRepository;

    public RecipesController(IRecipeRepository recipeRepository, ICategoryRepository categoryRepository)
    {
        _recipeRepository = recipeRepository;
        _categoryRepository = categoryRepository;
    }

    // GET /api/recipes?category=corba&q=mercimek&page=1
    // Üç parametre de adresin sonundaki ?... kısmından gelir ve isteğe bağlıdır.
    [HttpGet]
    public ActionResult<RecipeListDto> GetRecipes(string? category, string? q, int page = 1)
    {
        // Olmayan kategori 404 döner, liste sayfasındaki kuralın aynısı.
        if(!string.IsNullOrEmpty(category) && _categoryRepository.GetByUrl(category) == null)
        {
            return NotFound();
        }

        // 0 ya da eksi sayfa istenirse ilk sayfa verilir.
        if(page < 1)
        {
            page = 1;
        }

        // Toplam sayfa hesabı PageInfo içinde hazır, burada yeniden yazılmaz.
        var pageInfo = new PageInfo
        {
            CurrentPage = page,
            PageSize = PageSize,
            TotalItems = _recipeRepository.GetRecipesCount(category, q)
        };

        return new RecipeListDto
        {
            Page = pageInfo.CurrentPage,
            PageSize = pageInfo.PageSize,
            TotalItems = pageInfo.TotalItems,
            TotalPages = pageInfo.TotalPages,
            Items = _recipeRepository.GetRecipes(category, q, page, PageSize)
                .Select(r => new RecipeListItemDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Url = r.Url,
                    Categories = r.Categories.Select(c => c.Name).ToList(),
                    TotalMinutes = r.PrepMinutes + r.CookMinutes,
                    Difficulty = GetDifficultyName(r.Difficulty)
                })
                .ToList()
        };
    }

    // GET /api/recipes/1
    // {id}: adresin sonundaki sayı, aynı adlı parametreye dolar.
    [HttpGet("{id}")]
    public ActionResult<RecipeDetailDto> GetRecipe(int id)
    {
        var recipe = _recipeRepository.GetById(id);
        if(recipe == null)
        {
            return NotFound();
        }

        return new RecipeDetailDto
        {
            Id = recipe.Id,
            Name = recipe.Name,
            Url = recipe.Url,
            Description = recipe.Description,
            PrepMinutes = recipe.PrepMinutes,
            CookMinutes = recipe.CookMinutes,
            Servings = recipe.Servings,
            Difficulty = GetDifficultyName(recipe.Difficulty),
            Categories = recipe.Categories.Select(c => c.Name).ToList(),
            // Malzemeler formda girildikleri sırayla gelir, sıralamayı repository yapar.
            Ingredients = recipe.RecipeIngredients
                .Select(ri => new RecipeIngredientDto
                {
                    Name = ri.Ingredient.Name,
                    Amount = ri.Amount
                })
                .ToList(),
            // Her satır bir adım, boş satırlar sayılmaz.
            Steps = recipe.Instructions
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList()
        };
    }

    // Enum adları İngilizce, API Türkçe karşılıklarını verir.
    // switch: soldaki değere uyan satırın sağındaki sonucu verir. _ : hiçbiri uymazsa.
    private static string GetDifficultyName(Difficulty.DifficultyLevel difficulty)
    {
        return difficulty switch
        {
            Difficulty.DifficultyLevel.Easy => "Kolay",
            Difficulty.DifficultyLevel.Medium => "Orta",
            Difficulty.DifficultyLevel.Hard => "Zor",
            _ => difficulty.ToString()
        };
    }
}