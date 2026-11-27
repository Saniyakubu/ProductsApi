using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ProductsApi.Migrations
{
    /// <inheritdoc />
    public partial class bookdataadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Genre", "IsAvailable", "Price", "Title" },
                values: new object[,]
                {
                    { 1, "James Clear", "Self Help", true, 15000.0, "Atomic Habits" },
                    { 2, "Robert Martin", "Technology", true, 22000.0, "Clean Code" },
                    { 3, "Robert Kiyosaki", "Finance", false, 12000.0, "Rich Dad Poor Dad" },
                    { 4, "Paulo Coelho", "Fiction", true, 10000.0, "The Alchemist" },
                    { 5, "Cal Newport", "Productivity", false, 18000.0, "Deep Work" },
                    { 6, "Morgan Housel", "Finance", true, 16000.0, "The Psychology of Money" },
                    { 7, "Robert Martin", "Technology", true, 25000.0, "Clean Architecture" },
                    { 8, "Napoleon Hill", "Finance", false, 14000.0, "Think and Grow Rich" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
