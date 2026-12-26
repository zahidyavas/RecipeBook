using Microsoft.AspNetCore.Mvc;
using RecipeBook.Data.Abstract;
using RecipeBook.Web.Models;

namespace RecipeBook.Web.Controllers
{
    public class RecipeController : Controller
    {
        private const int PageSize = 6;

        private readonly IRecipeRepository _recipeRepository;
        private readonly ICategoryRepository _categoryRepository;
        public RecipeController(IRecipeRepository recipeRepository, ICategoryRepository categoryRepository)
        {
            _recipeRepository = recipeRepository;
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index(string? category, string? q, int page = 1)
        {
            if(page < 1)
            {
                return RedirectToAction("Index", new { category, q,page = 1 });
            }

            string? categoryName = null;
            if(!string.IsNullOrEmpty(category))
            {
                var selectedCategory = _categoryRepository.GetByUrl(category);
                if(selectedCategory == null)
                {
                    return NotFound();
                }
                categoryName = selectedCategory.Name;
            }
            var model = new RecipeListViewModel {
                CategoryName = categoryName,
                Search = q,
                Recipes = _recipeRepository.GetRecipes(category, q, page, PageSize)
                .Select(r => new RecipeCardViewModel
                {
                    Name = r.Name,
                    Url = r.Url,
                    Description = r.Description,
                    Difficulty = r.Difficulty.ToString(),
                    Categories = r.Categories.Select(c => c.Name).ToList(),
                    TotalMinutes = r.CookMinutes + r.PrepMinutes
                })
                .ToList(),
                PageInfo = new PageInfo
                {
                    CurrentPage = page,
                    TotalItems = _recipeRepository.GetRecipesCount(category, q),
                    PageSize = PageSize
                }
            };
            return View(model);
        }
    }
}
