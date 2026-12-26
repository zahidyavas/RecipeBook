using System;

namespace RecipeBook.Web.Models;

public class RecipeListViewModel
{
    public List<RecipeCardViewModel> Recipes { get; set; } = new List<RecipeCardViewModel>();
    public PageInfo PageInfo { get; set; } = new PageInfo();
    public string? CategoryName { get; set; }
    public string? Search { get; set; }
}
