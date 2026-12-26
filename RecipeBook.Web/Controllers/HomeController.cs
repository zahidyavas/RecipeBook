using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RecipeBook.Web.Models;

namespace RecipeBook.Web.Controllers;

// Yalnızca hata sayfasını gösterir. Ana sayfayı RecipeController açar.
public class HomeController : Controller
{
    // Tarayıcı bu sayfayı saklamasın, her hatada yenisini istesin.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    // Beklenmeyen bir hata olunca Program.cs içindeki UseExceptionHandler bu action'ı çalıştırır.
    public IActionResult Error()
    {
        // RequestId: isteğin numarası, hatayı loglarda bulmaya yarar.
        // ?? : soldaki değer null ise sağdakini kullan.
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
