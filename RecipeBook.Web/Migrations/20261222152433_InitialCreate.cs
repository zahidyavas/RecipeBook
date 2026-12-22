using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RecipeBook.Web.Migrations;

/// <inheritdoc />
public partial class _20261222152433_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Url = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Recipes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Url = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Instructions = table.Column<string>(type: "TEXT", nullable: false),
                PrepMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                CookMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                Servings = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Difficulty = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recipes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RecipeCategory",
            columns: table => new
            {
                RecipeId = table.Column<int>(type: "INTEGER", nullable: false),
                CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeCategory", x => new { x.CategoryId, x.RecipeId });
                table.ForeignKey(
                    name: "FK_RecipeCategory_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RecipeCategory_Recipes_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Categories",
            columns: new[] { "Id", "Name", "Url" },
            values: new object[,]
            {
                { 1, "Çorba", "corba" },
                { 2, "Ana Yemek", "ana-yemek" },
                { 3, "Salata", "salata" },
                { 4, "Tatlı", "tatli" },
                { 5, "Kahvaltı", "kahvalti" },
                { 6, "İçecek", "icecek" }
            });

        migrationBuilder.InsertData(
            table: "Recipes",
            columns: new[] { "Id", "CookMinutes", "CreatedAt", "Description", "Difficulty", "Instructions", "Name", "PrepMinutes", "Servings", "Url" },
            values: new object[,]
            {
                { 1, 30, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klasik kırmızı mercimek çorbası.", 1, "Mercimeği yıkayın.\nSoğanla birlikte haşlayın.\nBlenderdan geçirin.", "Mercimek Çorbası", 10, 4, "mercimek-corbasi" },
                { 2, 40, new DateTime(2026, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lezzetli ve besleyici bir çorba.", 1, "Mercimeği ve bulguru yıkayın.\nSoğanla birlikte haşlayın.\nBlenderdan geçirin.", "Ezo Gelin Çorbası", 15, 4, "ezo-gelin-corbasi" },
                { 3, 45, new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Patlıcan ve kıyma ile yapılan klasik bir Türk yemeği.", 2, "Patlıcanları kızartın.\nKıymayı kavurun.\nPatlıcanları doldurun ve fırında pişirin.", "Karnıyarık", 20, 4, "karniyarik" },
                { 4, 30, new DateTime(2026, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Küçük hamur parçaları ile yapılan geleneksel bir Türk yemeği.", 3, "Hamuru açın ve küçük parçalar kesin.\nKıymayı hazırlayın ve hamurları doldurun.\nMantıları haşlayın ve yoğurt ile servis edin.", "Mantı", 60, 4, "manti" },
                { 5, 0, new DateTime(2026, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Taze sebzelerle yapılan hafif ve ferahlatıcı bir salata.", 1, "Domates, salatalık, biber ve soğanı doğrayın.\nZeytinyağı ve limon suyu ile karıştırın.", "Çoban Salatası", 10, 4, "coban-salatasi" },
                { 6, 20, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Klasik bir Türk tatlısı.", 2, "İrmiği kavurun.\nŞeker ve suyu ekleyin.\nKıvam alana kadar karıştırın.", "İrmik Helvası", 10, 4, "irmik-helvasi" },
                { 7, 40, new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fırında pişirilen geleneksel bir Türk tatlısı.", 2, "Sütü kaynatın.\nPirinç ve şekeri ekleyin.\nFırında pişirin ve soğumaya bırakın.", "Sütlaç", 15, 4, "sutlac" },
                { 8, 15, new DateTime(2026, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Yumurtalı ve domatesli bir kahvaltılık.", 1, "Domatesleri doğrayın.\nBiberleri kavurun.\nYumurtaları ekleyin ve karıştırın.", "Menemen", 10, 2, "menemen" }
            });

        migrationBuilder.InsertData(
            table: "RecipeCategory",
            columns: new[] { "CategoryId", "RecipeId" },
            values: new object[,]
            {
                { 1, 1 },
                { 1, 2 },
                { 2, 3 },
                { 2, 4 },
                { 2, 8 },
                { 3, 5 },
                { 4, 6 },
                { 4, 7 },
                { 5, 8 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Url",
            table: "Categories",
            column: "Url",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RecipeCategory_RecipeId",
            table: "RecipeCategory",
            column: "RecipeId");

        migrationBuilder.CreateIndex(
            name: "IX_Recipes_Url",
            table: "Recipes",
            column: "Url",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RecipeCategory");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "Recipes");
    }
}
