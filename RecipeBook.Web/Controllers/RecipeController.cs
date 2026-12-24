using Microsoft.AspNetCore.Mvc;
using RecipeBook.Data.Abstract;
using RecipeBook.Web.Models;

namespace RecipeBook.Web.Controllers
{
    public class RecipeController : Controller
    {
        private const int PageSize = 6;

        private readonly IRecipeRepository _recipeRepository;
        public RecipeController(IRecipeRepository recipeRepository)
        {
            _recipeRepository = recipeRepository;
        }

        public IActionResult Index(int page = 1)
        {
            if(page < 1)
            {
                return RedirectToAction("Index", new { page = 1 });
            }

            var model = new RecipeListViewModel {
                Recipes = _recipeRepository.GetRecipes(page, PageSize)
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
                    TotalItems = _recipeRepository.GetRecipesCount(),
                    PageSize = PageSize
                }
            };
            return View(model);
        }
    }
}
