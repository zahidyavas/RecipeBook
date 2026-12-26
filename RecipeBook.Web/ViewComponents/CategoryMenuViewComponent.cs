using System;
using Microsoft.AspNetCore.Mvc;
using RecipeBook.Data.Abstract;
using RecipeBook.Web.Models;

namespace RecipeBook.Web.ViewComponents;

public class CategoryMenuViewComponent : ViewComponent
{
    private readonly ICategoryRepository _categoryRepository;
    public CategoryMenuViewComponent(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public IViewComponentResult Invoke()
    {
        string? selectedUrl = RouteData.Values["category"]?.ToString();

        var categories = _categoryRepository.GetAll()
            .Select(c => new CategoryMenuItemViewModel
            {
                Name = c.Name,
                Url = c.Url,
                IsSelected = c.Url == selectedUrl
            })
            .ToList();

        return View(categories);
    }
}
