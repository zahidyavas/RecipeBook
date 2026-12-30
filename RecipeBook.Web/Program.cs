using Microsoft.EntityFrameworkCore;
using RecipeBook.Data.Abstract;
using RecipeBook.Data.Concrete;

// Uygulama buradan başlar. İki bölüm vardır: önce servisler eklenir (builder), sonra isteklerin yolu kurulur (app).
// CreateBuilder: appsettings dosyalarını da okur.
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Controller ve View'ların çalışması için gereken servisler.
builder.Services.AddControllersWithViews(options =>
{
    // Sayı kutusuna harf yazılması gibi durumlarda çıkan hazır İngilizce mesajların Türkçesi.
    var messages = options.ModelBindingMessageProvider;
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"\"{value}\" geçerli bir değer değil.");
    messages.SetValueIsInvalidAccessor(value => $"\"{value}\" geçerli bir değer değil.");
});

// Veritabanı: SQLite kullanılır, bağlantı cümlesi appsettings.Development.json içinden okunur.
// MigrationsAssembly: migration dosyaları Data projesinde değil, Web projesinde durur.
builder.Services.AddDbContext<RecipeDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RecipeDbConnection"), p => p.MigrationsAssembly("RecipeBook.Web"))
);

// Dependency injection: "IRecipeRepository isteyene EFRecipeRepository ver" demektir.
// AddScoped: her istek için bir tane oluşturulur, istek bitince silinir.
builder.Services.AddScoped<IRecipeRepository, EFRecipeRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();
builder.Services.AddScoped<IIngredientRepository, EFIngredientRepository>();

// Servisler tamam, uygulama oluşturulur. Bundan sonrası isteklerin geçtiği adımlardır ve sıraları önemlidir.
var app = builder.Build();

// Configure the HTTP request pipeline.
// Geliştirme ortamı dışında: kullanıcı hatanın ayrıntısını değil, /Home/Error sayfasını görür.
// UseHsts: tarayıcıya bu siteye yalnızca HTTPS ile bağlanmasını söyler.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// http:// ile gelen isteği https:// adresine yönlendirir.
app.UseHttpsRedirection();

// 404 gibi boş cevapların yerine /Home/Status/404 sayfasını gösterir. {0} yerine hata kodu gelir.
app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");

// Gelen adresin hangi route'a uyduğunu bulur.
app.UseRouting();

// Yetki kontrolü. Şu an yetki isteyen sayfa yok.
app.UseAuthorization();

// wwwroot içindeki dosyaları (css, js, resimler) sunar.
app.MapStaticAssets();

// Route: hangi adresin hangi action'a gideceği. Yukarıdan aşağıya denenir, ilk uyan kullanılır.
// /tarifler ve /tarifler/corba -> RecipeController.Index
// {category?}: soru işareti bu parçanın yazılmayabileceğini gösterir.
app.MapControllerRoute(
    name: "recipe_list",
    pattern: "tarifler/{category?}",
    defaults: new { controller = "Recipe", action = "Index" })
    .WithStaticAssets();

// Tarif detayı: /tarif/mercimek-corbasi -> RecipeController.Details
app.MapControllerRoute(
    name: "recipe_detail",
    pattern: "tarif/{url}",
    defaults: new { controller = "Recipe", action = "Details" })
    .WithStaticAssets();

// Genel kural: /Controller/Action/Id. Yazılmayan parçalar için = işaretinden sonraki değer kullanılır.
// Bu yüzden / adresi de RecipeController.Index'i açar.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Recipe}/{action=Index}/{id?}")
    .WithStaticAssets();


// Uygulamayı başlatır ve istekleri dinler.
app.Run();
