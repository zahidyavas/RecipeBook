using System;

namespace RecipeBook.Web.Models;

// Sayfalama bilgileri. View, sayfa numaralarını bununla çizer.
public class PageInfo
{
    // Şu an açık olan sayfa.
    public int CurrentPage { get; set; }
    // Bir sayfadaki tarif sayısı.
    public int PageSize { get; set; }
    // Filtreye uyan toplam tarif sayısı.
    public int TotalItems { get; set; }
    // Toplam sayfa sayısı. Ceiling yukarı yuvarlar: 8 / 6 = 1,33 -> 2 sayfa.
    // (decimal) yazılmasaydı tam sayı bölmesi yapılır, 8 / 6 = 1 çıkardı ve son 2 tarif görünmezdi.
    public int TotalPages => (int)Math.Ceiling((decimal)TotalItems / PageSize);
}
