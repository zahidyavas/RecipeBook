using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RecipeBook.Data.Helpers;

public class SlugHelper
{
    public static string Create(string text)
    {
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

        return Regex.Replace(slug, "[^a-z0-9]+", "-").Trim('-');
    }
}
