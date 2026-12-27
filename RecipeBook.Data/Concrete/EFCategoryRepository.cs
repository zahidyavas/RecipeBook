using System;
using RecipeBook.Data.Abstract;

namespace RecipeBook.Data.Concrete;

// ICategoryRepository içindeki metotların EF Core ile yazılmış hâli.
public class EFCategoryRepository : ICategoryRepository
{
    // Veritabanına bu nesneyle ulaşılır. readonly: constructor'dan sonra değiştirilemez.
    private readonly RecipeDbContext _context;
    // Constructor. RecipeDbContext'i biz oluşturmayız, ASP.NET Core buraya kendisi verir (dependency injection).
    public EFCategoryRepository(RecipeDbContext context)
    {
        _context = context;
    }

    public List<Category> GetAll()
    {
        // OrderBy: Id'ye göre sıralar. Ada göre sıralasaydık SQLite "Çorba" ile "İçecek"i en sona atardı.
        // ToList: sorguyu veritabanında çalıştırır ve sonucu listeye çevirir.
        return _context.Categories.OrderBy(c => c.Id).ToList();
    }

    public Category? GetByUrl(string url)
    {
        // FirstOrDefault: koşula uyan ilk kaydı getirir, hiç kayıt yoksa hata vermez, null döner.
        return _context.Categories.FirstOrDefault(c => c.Url == url);
    }

    public List<Category> GetByIds(List<int> ids)
    {
        // Contains: Id'si listede olan kategoriler kalır.
        return _context.Categories.Where(c => ids.Contains(c.Id)).ToList();
    }
}
