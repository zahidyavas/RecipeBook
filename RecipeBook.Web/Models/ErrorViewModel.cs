namespace RecipeBook.Web.Models;

// Hata sayfasının modeli.
public class ErrorViewModel
{
    // Hata veren isteğin numarası.
    public string? RequestId { get; set; }

    // => : değeri saklanmaz, her okunduğunda hesaplanır. Numara varsa true olur.
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
