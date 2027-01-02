namespace RecipeBook.Web.Dtos;

// GET /api/recipes cevabı: sayfa bilgisi ve o sayfadaki tarifler.
public class RecipeListDto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public List<RecipeListItemDto> Items { get; set; } = new List<RecipeListItemDto>();
}