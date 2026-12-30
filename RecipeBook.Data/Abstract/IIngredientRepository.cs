using System;
using RecipeBook.Data.Concrete;

namespace RecipeBook.Data.Abstract;

public interface IIngredientRepository
{
    // Bu adda malzeme varsa onu, yoksa yeni bir malzeme nesnesi verir.
    Ingredient GetOrCreate(string name);
}
