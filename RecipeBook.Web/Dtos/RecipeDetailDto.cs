namespace RecipeBook.Web.Dtos;

// GET /api/recipes/1 cevabı: tarifin tamamı.
public class RecipeDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PrepMinutes { get; set; }
    public int CookMinutes { get; set; }
    public int Servings { get; set; }
    public string Difficulty { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new List<string>();
    public List<RecipeIngredientDto> Ingredients { get; set; } = new List<RecipeIngredientDto>();
    // Yapılış metninin satırlara bölünmüş hâli.
    public List<string> Steps { get; set; } = new List<string>();
}