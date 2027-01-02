namespace RecipeBook.Web.Dtos;

// Liste cevabındaki tek bir tarif.
// DTO (Data Transfer Object): API'nin dışarıya gönderdiği bilgilerin kalıbı.
public class RecipeListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    // Tarifin kategorileri.
    public List<string> Categories { get; set; } = new List<string>();
    public int TotalMinutes { get; set; }
    // "Kolay", "Orta" ya da "Zor".
    public string Difficulty { get; set; } = string.Empty;
}