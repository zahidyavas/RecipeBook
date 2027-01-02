namespace RecipeBook.Web.Dtos;

// Tek tarif cevabındaki bir malzeme satırı.
public class RecipeIngredientDto
{
    public string Name { get; set; } = string.Empty;
    public string Amount { get; set; } = string.Empty;
}