using RecipeBook.Data.Abstract;
using RecipeBook.Data.Helpers;

namespace RecipeBook.Data.Concrete;

public class EFIngredientRepository : IIngredientRepository
{
    private readonly RecipeDbContext _context;
    public EFIngredientRepository(RecipeDbContext context)
    {
        _context = context;
    }

    public Ingredient GetOrCreate(string name)
    {
        string normalizedName = IngredientHelper.Normalize(name);

        // ?? : soldaki null ise (malzeme bulunamadıysa) sağdaki yeni nesne kullanılır.
        // Yeni malzeme burada kaydedilmez, tarif kaydedilirken onunla birlikte eklenir.
        return _context.Ingredients.FirstOrDefault(i => i.Name == normalizedName)
            ?? new Ingredient { Name = normalizedName };
    }
}