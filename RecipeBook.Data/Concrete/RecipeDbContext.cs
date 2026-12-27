using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace RecipeBook.Data.Concrete;

// Veritabanının C# tarafındaki karşılığı. DbContext, EF Core'dan gelen hazır sınıftır.
public class RecipeDbContext : DbContext
{
    // options: hangi veritabanının kullanılacağı gibi ayarlar. Program.cs içindeki AddDbContext'ten gelir.
    // : base(options) bu ayarları DbContext sınıfına iletir.
    public RecipeDbContext(DbContextOptions<RecipeDbContext> options) : base(options)
    {
    }

    // DbSet: bir tabloyu temsil eder. _context.Recipes yazınca Recipes tablosu sorgulanır.
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();

    // Tabloların kuralları ve başlangıç verisi burada tanımlanır.
    // Burada bir şey değişirse yeni bir migration oluşturmak gerekir.
    // override: DbContext içindeki hazır metodun yerine bizimki çalışır.
    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // EF Core için gerekli olan temel yapılandırmayı çağırır.

        // Çoka çok ilişki: bir tarifin çok kategorisi, bir kategorinin çok tarifi vardır.
        // UsingEntity: aradaki tablo olarak RecipeCategory kullanılır.
        modelBuilder.Entity<Recipe>()
            .HasMany(r => r.Categories)
            .WithMany(c=> c.Recipes)
            .UsingEntity<RecipeCategory>();
        
        // IsUnique: aynı Url iki kez kaydedilemez. Böylece bir adres tek bir tarifi ya da kategoriyi gösterir.
        // HasIndex: Url'si tam bilinen kaydı bulmayı da hızlandırır (GetByUrl gibi).
        modelBuilder.Entity<Recipe>().HasIndex(r => r.Url).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(c => c.Url).IsUnique();
        // Anahtar iki sütundan oluşur: aynı malzeme bir tarifte yalnızca bir kez bulunabilir.
        modelBuilder.Entity<RecipeIngredient>().HasKey(ri => new { ri.RecipeId, ri.IngredientId });
        // Aynı malzeme Ingredients tablosuna iki kez eklenemez.
        modelBuilder.Entity<Ingredient>().HasIndex(i => i.Name).IsUnique();

        // HasData (seed verisi): tablo boş kalmasın diye migration ile eklenen başlangıç kayıtları.
        // Id'ler burada elle yazılır, çünkü EF Core kayıtları Id'lerinden tanır.
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Çorba", Url = "corba" },
            new Category { Id = 2, Name = "Ana Yemek", Url = "ana-yemek" },
            new Category { Id = 3, Name = "Salata", Url = "salata" },
            new Category { Id = 4, Name = "Tatlı", Url = "tatli" },
            new Category { Id = 5, Name = "Kahvaltı", Url = "kahvalti" },
            new Category { Id = 6, Name = "İçecek", Url = "icecek" }
        );

        // Örnek tarifler. Instructions içindeki \n satır sonudur, her satır bir adımdır.
        // Tarihler sabittir. DateTime.Now yazılsaydı değer her seferinde değişir, EF Core sürekli yeni migration isterdi.
        modelBuilder.Entity<Recipe>().HasData(
            new Recipe
            {
                Id = 1,
                Name = "Mercimek Çorbası",
                Url = "mercimek-corbasi",
                Description = "Klasik kırmızı mercimek çorbası.",
                Instructions = "Mercimeği yıkayın.\nSoğanla birlikte haşlayın.\nBlenderdan geçirin.",
                PrepMinutes = 10,
                CookMinutes = 30,
                Servings = 4,
                Difficulty = Difficulty.DifficultyLevel.Easy,
                CreatedAt = new DateTime(2026, 12, 20)
            },
            new Recipe
            {
                Id = 2,
                Name = "Ezo Gelin Çorbası",
                Url = "ezo-gelin-corbasi",
                Description = "Lezzetli ve besleyici bir çorba.",
                Instructions = "Mercimeği ve bulguru yıkayın.\nSoğanla birlikte haşlayın.\nBlenderdan geçirin.",
                PrepMinutes = 15,
                CookMinutes = 40,
                Servings = 4,
                Difficulty = Difficulty.DifficultyLevel.Easy,
                CreatedAt = new DateTime(2026, 12, 21)
            },
            new Recipe
            {
                Id = 3,
                Name = "Karnıyarık",
                Url = "karniyarik",
                Description = "Patlıcan ve kıyma ile yapılan klasik bir Türk yemeği.",
                Instructions = "Patlıcanları kızartın.\nKıymayı kavurun.\nPatlıcanları doldurun ve fırında pişirin.",
                PrepMinutes = 20,
                CookMinutes = 45,
                Servings = 4,
                Difficulty = Difficulty.DifficultyLevel.Medium,
                CreatedAt = new DateTime(2026, 12, 21)
            },
            new Recipe
            {
                Id = 4,
                Name = "Mantı",
                Url = "manti",
                Description = "Küçük hamur parçaları ile yapılan geleneksel bir Türk yemeği.",
                Instructions = "Hamuru açın ve küçük parçalar kesin.\nKıymayı hazırlayın ve hamurları doldurun.\nMantıları haşlayın ve yoğurt ile servis edin.",
                PrepMinutes = 60,
                CookMinutes = 30,
                Servings = 4,
                Difficulty = Difficulty.DifficultyLevel.Hard,
                CreatedAt = new DateTime(2026, 12, 19)
            },
            new Recipe
            {
                Id = 5,
                Name = "Çoban Salatası",
                Url = "coban-salatasi",
                Description = "Taze sebzelerle yapılan hafif ve ferahlatıcı bir salata.",
                Instructions = "Domates, salatalık, biber ve soğanı doğrayın.\nZeytinyağı ve limon suyu ile karıştırın.",
                PrepMinutes = 10,
                CookMinutes = 0,
                Servings = 4,
                Difficulty = Difficulty.DifficultyLevel.Easy,
                CreatedAt = new DateTime(2026, 12, 22)
            },
            new Recipe
            {
                Id = 6,
                Name = "İrmik Helvası",
                Url = "irmik-helvasi",
                Description = "Klasik bir Türk tatlısı.",
                Instructions = "İrmiği kavurun.\nŞeker ve suyu ekleyin.\nKıvam alana kadar karıştırın.",
                PrepMinutes = 10,
                CookMinutes = 20,
                Servings = 4,
                Difficulty = Difficulty.DifficultyLevel.Medium,
                CreatedAt = new DateTime(2026, 12, 15)
            },
            new Recipe
            {
                Id = 7,
                Name = "Sütlaç",
                Url = "sutlac",
                Description = "Fırında pişirilen geleneksel bir Türk tatlısı.",
                Instructions = "Sütü kaynatın.\nPirinç ve şekeri ekleyin.\nFırında pişirin ve soğumaya bırakın.",
                PrepMinutes = 15,
                CookMinutes = 40,
                Servings = 4,
                Difficulty = Difficulty.DifficultyLevel.Medium,
                CreatedAt = new DateTime(2026, 12, 12)
            },
            new Recipe
            {
                Id = 8,
                Name = "Menemen",
                Url = "menemen",
                Description = "Yumurtalı ve domatesli bir kahvaltılık.",
                Instructions = "Domatesleri doğrayın.\nBiberleri kavurun.\nYumurtaları ekleyin ve karıştırın.",
                PrepMinutes = 10,
                CookMinutes = 15,
                Servings = 2,
                Difficulty = Difficulty.DifficultyLevel.Easy,
                CreatedAt = new DateTime(2026, 12, 11)
            }
        );

        // Tarif ve kategori eşleşmeleri. İlk satır: 1 numaralı tarif (Mercimek Çorbası), 1 numaralı kategoride (Çorba).
        modelBuilder.Entity<RecipeCategory>().HasData(
            new RecipeCategory { RecipeId = 1, CategoryId = 1 },
            new RecipeCategory { RecipeId = 2, CategoryId = 1 },
            new RecipeCategory { RecipeId = 3, CategoryId = 2 },
            new RecipeCategory { RecipeId = 4, CategoryId = 2 },
            new RecipeCategory { RecipeId = 5, CategoryId = 3 },
            new RecipeCategory { RecipeId = 6, CategoryId = 4 },
            new RecipeCategory { RecipeId = 7, CategoryId = 4 },
            // Menemen iki kategoride birden: Ana Yemek ve Kahvaltı.
            new RecipeCategory { RecipeId = 8, CategoryId = 2 },
            new RecipeCategory { RecipeId = 8, CategoryId = 5 }
        );

        // Malzemeler. Her malzeme bir kez yazılır, tariflere aşağıdaki tabloyla bağlanır.
        modelBuilder.Entity<Ingredient>().HasData(
            new Ingredient { Id = 1, Name = "kırmızı mercimek" },
            new Ingredient { Id = 2, Name = "soğan" },
            new Ingredient { Id = 3, Name = "su" },
            new Ingredient { Id = 4, Name = "tuz" },
            new Ingredient { Id = 5, Name = "ince bulgur" },
            new Ingredient { Id = 6, Name = "domates salçası" },
            new Ingredient { Id = 7, Name = "nane" },
            new Ingredient { Id = 8, Name = "patlıcan" },
            new Ingredient { Id = 9, Name = "kıyma" },
            new Ingredient { Id = 10, Name = "domates" },
            new Ingredient { Id = 11, Name = "sivri biber" },
            new Ingredient { Id = 12, Name = "sıvı yağ" },
            new Ingredient { Id = 13, Name = "un" },
            new Ingredient { Id = 14, Name = "yumurta" },
            new Ingredient { Id = 15, Name = "yoğurt" },
            new Ingredient { Id = 16, Name = "salatalık" },
            new Ingredient { Id = 17, Name = "zeytinyağı" },
            new Ingredient { Id = 18, Name = "limon suyu" },
            new Ingredient { Id = 19, Name = "irmik" },
            new Ingredient { Id = 20, Name = "toz şeker" },
            new Ingredient { Id = 21, Name = "süt" },
            new Ingredient { Id = 22, Name = "pirinç" }
        );

        // Hangi tarifte hangi malzemeden ne kadar var?
        modelBuilder.Entity<RecipeIngredient>().HasData(
            // Mercimek Çorbası
            new RecipeIngredient { RecipeId = 1, IngredientId = 1, Amount = "1 su bardağı", SortOrder = 1 },
            new RecipeIngredient { RecipeId = 1, IngredientId = 2, Amount = "1 adet", SortOrder = 2 },
            new RecipeIngredient { RecipeId = 1, IngredientId = 3, Amount = "6 su bardağı", SortOrder = 3 },
            new RecipeIngredient { RecipeId = 1, IngredientId = 4, Amount = "1 tatlı kaşığı", SortOrder = 4 },
            // Ezo Gelin Çorbası
            new RecipeIngredient { RecipeId = 2, IngredientId = 1, Amount = "1 su bardağı", SortOrder = 1 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 5, Amount = "yarım çay bardağı", SortOrder = 2 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 2, Amount = "1 adet", SortOrder = 3 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 6, Amount = "1 yemek kaşığı", SortOrder = 4 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 3, Amount = "7 su bardağı", SortOrder = 5 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 7, Amount = "1 tatlı kaşığı", SortOrder = 6 },
            new RecipeIngredient { RecipeId = 2, IngredientId = 4, Amount = "1 tatlı kaşığı", SortOrder = 7 },
            // Karnıyarık
            new RecipeIngredient { RecipeId = 3, IngredientId = 8, Amount = "4 adet", SortOrder = 1 },
            new RecipeIngredient { RecipeId = 3, IngredientId = 9, Amount = "250 gr", SortOrder = 2 },
            new RecipeIngredient { RecipeId = 3, IngredientId = 2, Amount = "1 adet", SortOrder = 3 },
            new RecipeIngredient { RecipeId = 3, IngredientId = 10, Amount = "2 adet", SortOrder = 4 },
            new RecipeIngredient { RecipeId = 3, IngredientId = 12, Amount = "1 çay bardağı", SortOrder = 5 },
            new RecipeIngredient { RecipeId = 3, IngredientId = 4, Amount = "1 çay kaşığı", SortOrder = 6 },
            // Mantı
            new RecipeIngredient { RecipeId = 4, IngredientId = 13, Amount = "3 su bardağı", SortOrder = 1 },
            new RecipeIngredient { RecipeId = 4, IngredientId = 14, Amount = "1 adet", SortOrder = 2 },
            new RecipeIngredient { RecipeId = 4, IngredientId = 3, Amount = "yarım su bardağı", SortOrder = 3 },
            new RecipeIngredient { RecipeId = 4, IngredientId = 9, Amount = "200 gr", SortOrder = 4 },
            new RecipeIngredient { RecipeId = 4, IngredientId = 2, Amount = "1 adet", SortOrder = 5 },
            new RecipeIngredient { RecipeId = 4, IngredientId = 15, Amount = "2 su bardağı", SortOrder = 6 },
            new RecipeIngredient { RecipeId = 4, IngredientId = 4, Amount = "1 tatlı kaşığı", SortOrder = 7 },
            // Çoban Salatası
            new RecipeIngredient { RecipeId = 5, IngredientId = 10, Amount = "3 adet", SortOrder = 1 },
            new RecipeIngredient { RecipeId = 5, IngredientId = 16, Amount = "2 adet", SortOrder = 2 },
            new RecipeIngredient { RecipeId = 5, IngredientId = 11, Amount = "2 adet", SortOrder = 3 },
            new RecipeIngredient { RecipeId = 5, IngredientId = 2, Amount = "1 adet", SortOrder = 4 },
            new RecipeIngredient { RecipeId = 5, IngredientId = 17, Amount = "3 yemek kaşığı", SortOrder = 5 },
            new RecipeIngredient { RecipeId = 5, IngredientId = 18, Amount = "2 yemek kaşığı", SortOrder = 6 },
            new RecipeIngredient { RecipeId = 5, IngredientId = 4, Amount = "göz kararı", SortOrder = 7 },
            // İrmik Helvası
            new RecipeIngredient { RecipeId = 6, IngredientId = 19, Amount = "1 su bardağı", SortOrder = 1 },
            new RecipeIngredient { RecipeId = 6, IngredientId = 20, Amount = "1 su bardağı", SortOrder = 2 },
            new RecipeIngredient { RecipeId = 6, IngredientId = 3, Amount = "2 su bardağı", SortOrder = 3 },
            // Sütlaç
            new RecipeIngredient { RecipeId = 7, IngredientId = 21, Amount = "1 litre", SortOrder = 1 },
            new RecipeIngredient { RecipeId = 7, IngredientId = 22, Amount = "1 çay bardağı", SortOrder = 2 },
            new RecipeIngredient { RecipeId = 7, IngredientId = 20, Amount = "1 su bardağı", SortOrder = 3 },
            // Menemen
            new RecipeIngredient { RecipeId = 8, IngredientId = 10, Amount = "4 adet", SortOrder = 1 },
            new RecipeIngredient { RecipeId = 8, IngredientId = 11, Amount = "3 adet", SortOrder = 2 },
            new RecipeIngredient { RecipeId = 8, IngredientId = 14, Amount = "3 adet", SortOrder = 3 },
            new RecipeIngredient { RecipeId = 8, IngredientId = 12, Amount = "2 yemek kaşığı", SortOrder = 4 },
            new RecipeIngredient { RecipeId = 8, IngredientId = 4, Amount = "göz kararı", SortOrder = 5 }
        );
    }
}
