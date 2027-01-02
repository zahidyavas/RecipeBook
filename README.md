<p align="center">
  <img src="docs/images/kapak.png" alt="Tarif Defteri'nin liste sayfası ve telefondaki detay sayfası">
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white" alt=".NET 11">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2B%20Web%20API-1b4794" alt="ASP.NET Core MVC ve Web API">
  <img src="https://img.shields.io/badge/EF%20Core-11-2c7540" alt="Entity Framework Core 11">
  <img src="https://img.shields.io/badge/SQLite-003B57?logo=sqlite&logoColor=white" alt="SQLite">
</p>

# Tarif Defteri

Ev tarifleri deftere, mesajlara ve ekran görüntülerine dağılır, gerektiğinde bulunamaz. Tarif Defteri hepsini tek yerde toplar: tarif bir kez girilir, sonra kategoriden ya da adından bulunur. Aynı tarifler bir Web API ile JSON olarak da okunabilir.

**Öne çıkanlar:** katmanlı mimari · repository pattern · dependency injection · çoka çok ilişkiler · iki taraflı form doğrulama · DTO kullanan REST API

[Ekranlar](#ekranlar) · [Mimari](#mimari) · [Teknik kararlar](#teknik-kararlar) · [API](#api) · [Kurulum](#kurulum)

## Ekranlar

| Tarif detayı | Ekleme ve düzenleme formu |
| --- | --- |
| ![Ezo Gelin Çorbası'nın süreleri, malzemeleri ve adımları](docs/images/detay.png) | ![Zorluk, süre ve malzeme satırlarını gösteren tarif formu](docs/images/form.png) |

- Kartlı liste, sayfalama, kategori menüsü ve arama birlikte çalışır
- Malzeme satırları sayfa yenilenmeden eklenir ve çıkarılır
- Silmeden önce onay istenir, işlem sonunda kısa bir mesaj görünür
- Bütün sayfalar telefon genişliğinde de kullanılabilir

## Mimari

Çözüm iki projeden oluşur. `RecipeBook.Data` web sayfalarını hiç bilmez, bu yüzden sayfalar ve API aynı sorguları paylaşır.

```mermaid
flowchart TD
    Browser(["Tarayıcı"]) --> MVC
    Client(["Başka bir program"]) --> API

    subgraph Web["RecipeBook.Web"]
        MVC["RecipeController<br/>Razor sayfaları, ViewModel"]
        API["RecipesController<br/>JSON, DTO"]
    end

    subgraph Data["RecipeBook.Data"]
        Abstract["Abstract<br/>Repository interface'leri"]
        Concrete["Concrete<br/>EF Core repository'leri"]
        Context["RecipeDbContext"]
        Abstract -. uygulayan .-> Concrete
        Concrete --> Context
    end

    MVC --> Abstract
    API --> Abstract
    Context --> DB[("SQLite")]
```

Controller'lar yalnızca interface'leri tanır. Hangi sınıfın kullanılacağı [Program.cs](RecipeBook.Web/Program.cs) içinde dependency injection ile belirlenir.

## Teknik kararlar

| Sorun | Çözüm | Kod |
| --- | --- | --- |
| `çorba`, `ÇORBA` ve `corba` aynı sonucu vermeli | Tarif adı ve aranan kelime aynı metotla sadeleştirilir, arama bu sade metin üzerinde yapılır | [SlugHelper](RecipeBook.Data/Helpers/SlugHelper.cs) |
| Malzemenin miktarı tarife göre değişir | Ara tablo yalnızca iki tabloyu bağlamaz, miktarı ve sırayı da taşır. Anahtarı iki sütundan oluşur | [RecipeIngredient](RecipeBook.Data/Concrete/RecipeIngredient.cs) |
| İki ilişkili liste birlikte çekilince satırlar çarpılarak çoğalır | `AsSplitQuery` ile kategoriler ve malzemeler ayrı sorgularla gelir | [EFRecipeRepository](RecipeBook.Data/Concrete/EFRecipeRepository.cs) |
| Liste ile sayfa sayısı birbirinden ayrılmamalı | Filtre tek bir `IQueryable` metodundadır, liste, sayı ve API onu kullanır | [EFRecipeRepository](RecipeBook.Data/Concrete/EFRecipeRepository.cs) |
| Aynı adlı iki tarif aynı adresi almamalı | Adres benzersiz üretilir (`menemen-2`), veritabanında unique index ile korunur | [RecipeDbContext](RecipeBook.Data/Concrete/RecipeDbContext.cs) |
| Form yalnızca izin verilen alanları değiştirmeli | Entity yerine ViewModel bağlanır, POST isteklerinde antiforgery token aranır | [RecipeController](RecipeBook.Web/Controllers/RecipeController.cs) |
| Sayfa yenilenince tarif ikinci kez kaydedilmemeli | Kayıttan sonra yönlendirme yapılır (Post/Redirect/Get) | [RecipeController](RecipeBook.Web/Controllers/RecipeController.cs) |
| Entity doğrudan JSON'a çevrilince ilişkiler sonsuz döngüye girer | API, dışarıya ne göndereceğini belirleyen DTO'lar döndürür | [Dtos](RecipeBook.Web/Dtos) |

## API

API yalnızca okur, filtre ve sayfalama kuralları liste sayfasıyla aynıdır.

| İstek | Cevap |
| --- | --- |
| `GET /api/recipes` | Tarif listesi, sayfa başına 6 tarif |
| `GET /api/recipes?category=corba&q=mercimek&page=1` | Süzülmüş liste. Üç parametre de isteğe bağlıdır |
| `GET /api/recipes/1` | Malzemeleri ve adımlarıyla tek tarif |

Kategori ya da tarif bulunamazsa 404 döner.

<details>
<summary>Örnek cevap: <code>GET /api/recipes?category=corba&q=mercimek</code></summary>

```json
{
  "page": 1,
  "pageSize": 6,
  "totalItems": 1,
  "totalPages": 1,
  "items": [
    {
      "id": 1,
      "name": "Mercimek Çorbası",
      "url": "mercimek-corbasi",
      "categories": ["Çorba"],
      "totalMinutes": 40,
      "difficulty": "Kolay"
    }
  ]
}
```

</details>

## Kurulum

[.NET 11 SDK](https://dotnet.microsoft.com/download) gerekir. Migration aracı bilgisayarda yoksa bir kez kurulur:

```bash
dotnet tool install --global dotnet-ef
```

Sonra:

```bash
git clone https://github.com/zahidyavas/RecipeBook.git
cd RecipeBook
dotnet restore
cd RecipeBook.Web
dotnet ef database update
dotnet run
```

Uygulama <http://localhost:5055> adresinde, 6 kategori ve 8 örnek tarifle açılır.

<details>
<summary>Klasör yapısı</summary>

```text
RecipeBook.Data        Veri tarafı, web sayfalarını bilmez
  Abstract             Repository interface'leri
  Concrete             Entity'ler, repository'ler, RecipeDbContext
  Helpers              Adres ve malzeme adı düzenleyen metotlar
RecipeBook.Web         Sayfalar ve API
  Controllers          Sayfa istekleri
  Controllers/Api      API istekleri
  Dtos                 API'nin gönderdiği kalıplar
  Migrations           Veritabanı değişiklikleri
  Models               Sayfaların kullandığı ViewModel'ler
  ViewComponents       Kategori menüsü
  Views                Razor sayfaları
  wwwroot              CSS, JavaScript ve simgeler
```

</details>
