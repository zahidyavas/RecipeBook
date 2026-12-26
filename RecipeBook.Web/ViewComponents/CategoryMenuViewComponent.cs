using System;
using Microsoft.AspNetCore.Mvc;
using RecipeBook.Data.Abstract;
using RecipeBook.Web.Models;

namespace RecipeBook.Web.ViewComponents;

// Kategori menüsü. View component, sayfanın kendi verisini kendisi çeken bir parçasıdır.
// Bu sayede RecipeController'ın menüyle ilgilenmesi gerekmez.
// Views/Recipe/Index.cshtml içinde Component.InvokeAsync("CategoryMenu") ile çağrılır.
public class CategoryMenuViewComponent : ViewComponent
{
    // Kategoriler bu repository'den gelir.
    private readonly ICategoryRepository _categoryRepository;
    // Repository'yi ASP.NET Core verir (dependency injection).
    public CategoryMenuViewComponent(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    // Menü çağrılınca bu metot çalışır. Adı Invoke ya da InvokeAsync olmalıdır, ASP.NET Core bu adları arar.
    public IViewComponentResult Invoke()
    {
        // Adresteki {category?} parçasını okur: /tarifler/corba için "corba".
        // ?. : kategori yoksa hata vermez, sonuç null olur.
        string? selectedUrl = RouteData.Values["category"]?.ToString();

        var categories = _categoryRepository.GetAll()
            // Select: her kategoriyi (entity) menüde görünecek modele çevirir.
            .Select(c => new CategoryMenuItemViewModel
            {
                Name = c.Name,
                Url = c.Url,
                // Bu kategori adresteki kategoriyle aynıysa true olur, menüde renkli görünür.
                IsSelected = c.Url == selectedUrl
            })
            .ToList();

        // Views/Shared/Components/CategoryMenu/Default.cshtml dosyasını bu listeyle açar.
        return View(categories);
    }
}
