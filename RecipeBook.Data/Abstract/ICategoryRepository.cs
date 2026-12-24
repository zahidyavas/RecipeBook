using System;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Data.Abstract;

public interface ICategoryRepository
{
    List<Category> GetAll();
    Category? GetByUrl(string url); // buradaki soru işareti, bu metodun null dönebileceğini ifade eder. Yani, eğer verilen URL ile eşleşen bir kategori bulunamazsa, metod null dönebilir.
}
