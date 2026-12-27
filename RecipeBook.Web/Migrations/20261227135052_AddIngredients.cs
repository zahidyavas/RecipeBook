using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RecipeBook.Web.Migrations;

/// <inheritdoc />
public partial class _20261227135052_AddIngredients : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Ingredients",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ingredients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RecipeIngredients",
            columns: table => new
            {
                RecipeId = table.Column<int>(type: "INTEGER", nullable: false),
                IngredientId = table.Column<int>(type: "INTEGER", nullable: false),
                Amount = table.Column<string>(type: "TEXT", nullable: false),
                SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeIngredients", x => new { x.RecipeId, x.IngredientId });
                table.ForeignKey(
                    name: "FK_RecipeIngredients_Ingredients_IngredientId",
                    column: x => x.IngredientId,
                    principalTable: "Ingredients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RecipeIngredients_Recipes_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Ingredients",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "kırmızı mercimek" },
                { 2, "soğan" },
                { 3, "su" },
                { 4, "tuz" },
                { 5, "ince bulgur" },
                { 6, "domates salçası" },
                { 7, "nane" },
                { 8, "patlıcan" },
                { 9, "kıyma" },
                { 10, "domates" },
                { 11, "sivri biber" },
                { 12, "sıvı yağ" },
                { 13, "un" },
                { 14, "yumurta" },
                { 15, "yoğurt" },
                { 16, "salatalık" },
                { 17, "zeytinyağı" },
                { 18, "limon suyu" },
                { 19, "irmik" },
                { 20, "toz şeker" },
                { 21, "süt" },
                { 22, "pirinç" }
            });

        migrationBuilder.InsertData(
            table: "RecipeIngredients",
            columns: new[] { "IngredientId", "RecipeId", "Amount", "SortOrder" },
            values: new object[,]
            {
                { 1, 1, "1 su bardağı", 1 },
                { 2, 1, "1 adet", 2 },
                { 3, 1, "6 su bardağı", 3 },
                { 4, 1, "1 tatlı kaşığı", 4 },
                { 1, 2, "1 su bardağı", 1 },
                { 2, 2, "1 adet", 3 },
                { 3, 2, "7 su bardağı", 5 },
                { 4, 2, "1 tatlı kaşığı", 7 },
                { 5, 2, "yarım çay bardağı", 2 },
                { 6, 2, "1 yemek kaşığı", 4 },
                { 7, 2, "1 tatlı kaşığı", 6 },
                { 2, 3, "1 adet", 3 },
                { 4, 3, "1 çay kaşığı", 6 },
                { 8, 3, "4 adet", 1 },
                { 9, 3, "250 gr", 2 },
                { 10, 3, "2 adet", 4 },
                { 12, 3, "1 çay bardağı", 5 },
                { 2, 4, "1 adet", 5 },
                { 3, 4, "yarım su bardağı", 3 },
                { 4, 4, "1 tatlı kaşığı", 7 },
                { 9, 4, "200 gr", 4 },
                { 13, 4, "3 su bardağı", 1 },
                { 14, 4, "1 adet", 2 },
                { 15, 4, "2 su bardağı", 6 },
                { 2, 5, "1 adet", 4 },
                { 4, 5, "göz kararı", 7 },
                { 10, 5, "3 adet", 1 },
                { 11, 5, "2 adet", 3 },
                { 16, 5, "2 adet", 2 },
                { 17, 5, "3 yemek kaşığı", 5 },
                { 18, 5, "2 yemek kaşığı", 6 },
                { 3, 6, "2 su bardağı", 3 },
                { 19, 6, "1 su bardağı", 1 },
                { 20, 6, "1 su bardağı", 2 },
                { 20, 7, "1 su bardağı", 3 },
                { 21, 7, "1 litre", 1 },
                { 22, 7, "1 çay bardağı", 2 },
                { 4, 8, "göz kararı", 5 },
                { 10, 8, "4 adet", 1 },
                { 11, 8, "3 adet", 2 },
                { 12, 8, "2 yemek kaşığı", 4 },
                { 14, 8, "3 adet", 3 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_Name",
            table: "Ingredients",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredients_IngredientId",
            table: "RecipeIngredients",
            column: "IngredientId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RecipeIngredients");

        migrationBuilder.DropTable(
            name: "Ingredients");
    }
}
