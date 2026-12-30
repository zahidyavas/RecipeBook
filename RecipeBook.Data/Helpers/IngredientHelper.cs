using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RecipeBook.Data.Helpers;

public class IngredientHelper
{
    // Malzeme adını tek biçime getirir: "  Kırmızı   Mercimek " -> "kırmızı mercimek".
    public static string Normalize(string name)
    {
        // \s+ : art arda gelen boşluklar tek boşluğa iner.
        string text = Regex.Replace(name.Trim(), @"\s+", " ");
        return text.ToLower(new CultureInfo("tr-TR"));
    }
}
