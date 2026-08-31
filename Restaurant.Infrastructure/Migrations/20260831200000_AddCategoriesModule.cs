using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Restaurants.Infrastructure.persistence;

#nullable disable

namespace Restaurants.Infrastructure.Migrations
{
    [DbContext(typeof(RestaurantDbContext))]
    [Migration("20260831200000_AddCategoriesModule")]
    public partial class AddCategoriesModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO Categories (Name) VALUES
                (N'Italian'),
                (N'Chinese'),
                (N'Mexican'),
                (N'Indian'),
                (N'French'),
                (N'Japanese'),
                (N'Middle Eastern'),
                (N'Fast Food');
                """);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Restaurants",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE r
                SET r.CategoryId = c.Id
                FROM Restaurants r
                INNER JOIN Categories c ON c.Name = r.Category;
                """);

            migrationBuilder.Sql("""
                UPDATE Restaurants
                SET CategoryId = (SELECT TOP 1 Id FROM Categories ORDER BY Id)
                WHERE CategoryId IS NULL;
                """);

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Restaurants");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Restaurants",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Restaurants_CategoryId",
                table: "Restaurants",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Restaurants_Categories_CategoryId",
                table: "Restaurants",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Restaurants_Categories_CategoryId",
                table: "Restaurants");

            migrationBuilder.DropIndex(
                name: "IX_Restaurants_CategoryId",
                table: "Restaurants");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Restaurants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Italian");

            migrationBuilder.Sql("""
                UPDATE r
                SET r.Category = c.Name
                FROM Restaurants r
                INNER JOIN Categories c ON c.Id = r.CategoryId;
                """);

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Restaurants");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
