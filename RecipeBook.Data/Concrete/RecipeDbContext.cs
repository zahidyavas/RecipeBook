using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace RecipeBook.Data.Concrete;

public class RecipeDbContext : DbContext
{
    public RecipeDbContext(DbContextOptions<RecipeDbContext> options) : base(options)
    {
    }

    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Category> Categories => Set<Category>();

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // EF Core için gerekli olan temel yapılandırmayı çağırır.

        modelBuilder.Entity<Recipe>()
            .HasMany(r => r.Categories)
            .WithMany(c=> c.Recipes)
            .UsingEntity<RecipeCategory>();
        
        modelBuilder.Entity<Recipe>().HasIndex(r => r.Url).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(c => c.Url).IsUnique();

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Çorba", Url = "corba" },
            new Category { Id = 2, Name = "Ana Yemek", Url = "ana-yemek" },
            new Category { Id = 3, Name = "Salata", Url = "salata" },
            new Category { Id = 4, Name = "Tatlı", Url = "tatli" },
            new Category { Id = 5, Name = "Kahvaltı", Url = "kahvalti" },
            new Category { Id = 6, Name = "İçecek", Url = "icecek" }
        );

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
                CreatedAt = new DateTime(2026, 12, 22)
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
                CreatedAt = new DateTime(2026, 12, 23)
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
                CreatedAt = new DateTime(2026, 12, 24)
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
                CreatedAt = new DateTime(2026, 12, 25)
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
                CreatedAt = new DateTime(2026, 12, 26)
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
                CreatedAt = new DateTime(2026, 12, 27)
            }
        );

        modelBuilder.Entity<RecipeCategory>().HasData(
            new RecipeCategory { RecipeId = 1, CategoryId = 1 },
            new RecipeCategory { RecipeId = 2, CategoryId = 1 },
            new RecipeCategory { RecipeId = 3, CategoryId = 2 },
            new RecipeCategory { RecipeId = 4, CategoryId = 2 },
            new RecipeCategory { RecipeId = 5, CategoryId = 3 },
            new RecipeCategory { RecipeId = 6, CategoryId = 4 },
            new RecipeCategory { RecipeId = 7, CategoryId = 4 },
            new RecipeCategory { RecipeId = 8, CategoryId = 2 },
            new RecipeCategory { RecipeId = 8, CategoryId = 5 }
        );
    }
}
