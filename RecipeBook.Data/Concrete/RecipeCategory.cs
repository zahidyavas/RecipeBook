using System;

namespace RecipeBook.Data.Concrete;

// Ara tablo: hangi tarifin hangi kategoride olduğunu tutar.
// Çoka çok ilişki iki tabloyla kurulamaz, bu yüzden üçüncü bir tablo gerekir. Her satır bir eşleşmedir.
public class RecipeCategory
{
    // Recipes tablosundaki tarifin Id'si.
    public int RecipeId { get; set; }
    // Categories tablosundaki kategorinin Id'si.
    public int CategoryId { get; set; }
}
