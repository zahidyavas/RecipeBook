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