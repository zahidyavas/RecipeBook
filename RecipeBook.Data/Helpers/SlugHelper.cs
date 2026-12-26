using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RecipeBook.Data.Helpers;

// Bir metni adreste kullanılabilecek sade biçime çevirir: "Mercimek Çorbası" -> "mercimek-corbasi".
public class SlugHelper
{
    // static: nesne oluşturmadan, doğrudan SlugHelper.Create("...") diye çağrılır.
    public static string Create(string text)
    {
        // Önce küçük harfe çevrilir. tr-TR: Türkçe kuralları kullanılır (I -> ı, İ -> i).
        // Replace: sonra Türkçe harfler tek tek sade karşılıklarıyla değiştirilir.
        string slug = text.ToLower(new CultureInfo("tr-TR"))
            .Replace('ç', 'c')
            .Replace('ğ', 'g')
            .Replace('ı', 'i')
            .Replace('ö', 'o')
            .Replace('ş', 's')
            .Replace('ü', 'u')
            .Replace('â', 'a')
            .Replace('î', 'i')
            .Replace('û', 'u');

        // [^a-z0-9]+ : harf ve rakam dışındaki her şey (boşluk, virgül...) tek bir "-" olur.
        // Trim('-'): baştaki ve sondaki "-" işaretlerini siler.
        return Regex.Replace(slug, "[^a-z0-9]+", "-").Trim('-');
    }
}
