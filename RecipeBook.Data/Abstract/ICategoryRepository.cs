using System;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Data.Abstract;

// Interface yalnızca "hangi metotlar var" sorusunu cevaplar, kodları EFCategoryRepository içindedir.
// Controller bu interface'i tanır, verinin nereden geldiğini bilmez.
public interface ICategoryRepository
{
    // Bütün kategorileri getirir. Kategori menüsü kullanır.
    List<Category> GetAll();
    // Adresteki parçaya (örneğin "corba") göre tek kategori getirir.
    Category? GetByUrl(string url); // buradaki soru işareti, bu metodun null dönebileceğini ifade eder. Yani, eğer verilen URL ile eşleşen bir kategori bulunamazsa, metod null dönebilir.

    // Verilen Id'lere sahip kategorileri getirir. Formda işaretlenen kutular için kullanılır.
    List<Category> GetByIds(List<int> ids);
}
