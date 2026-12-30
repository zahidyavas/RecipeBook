using System.ComponentModel.DataAnnotations;

namespace RecipeBook.Web.Models;

// Formdaki tek bir malzeme satırı.
public class IngredientRowViewModel
{
    [StringLength(60, ErrorMessage = "Malzeme adı en fazla 60 karakter olabilir.")]
    public string? Name { get; set; }

    [StringLength(50, ErrorMessage = "Miktar en fazla 50 karakter olabilir.")]
    public string? Amount { get; set; }

    // İki kutusu da boş olan satır yok sayılır.
    public bool IsEmpty => string.IsNullOrWhiteSpace(Name) && string.IsNullOrWhiteSpace(Amount);
}