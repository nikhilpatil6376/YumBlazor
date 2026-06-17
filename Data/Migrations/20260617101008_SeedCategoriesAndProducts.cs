using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YumBlazor.Migrations
{
    /// <inheritdoc />
    public partial class SeedCategoriesAndProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Category",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 4, "Beverage" },
                    { 5, "Salad" },
                    { 6, "Soup" },
                    { 7, "Side Dish" },
                    { 8, "Pizza" },
                    { 9, "Burger" },
                    { 10, "Pasta" },
                    { 11, "Sandwich" },
                    { 12, "Seafood" },
                    { 13, "Breakfast" },
                    { 14, "Special" }
                });

            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "Price", "SpecialTag" },
                values: new object[,]
                {
                    { 1, 1, "Crispy, syrup-soaked Indian sweet served fresh.", "/images/default.png", "Jelebi", 20.00m, "Sweet" },
                    { 2, 1, "Toasted bread topped with tomatoes, basil, garlic, and olive oil.", "/images/product/eb1fca06-33e8-44fa-acbe-b906428040bb..jpg", "Bruschetta", 7.99m, "Chef's Pick" },
                    { 3, 2, "Tender grilled chicken served with seasoned vegetables and rice.", "/images/product/e89cfdea-6212-4a7f-a01b-4cbb276ae03c..jpg", "Grilled Chicken Plate", 16.99m, "Popular" },
                    { 4, 3, "Warm chocolate cake with a molten center and vanilla cream.", "/images/product/df7ed93c-a1b2-446e-be37-e1b67af9424b..jpg", "Chocolate Lava Cake", 8.49m, "Sweet" },
                    { 5, 4, "Refreshing lime soda served chilled.", "/images/product/d724da18-d558-4f95-bfbd-489612a56cb5..jpg", "Fresh Lime Soda", 3.99m, "Fresh" },
                    { 6, 5, "Crisp lettuce, cucumber, tomato, onion, and house dressing.", "/images/product/75b8200b-682c-4304-86ee-86bf5ade95d4..jpg", "Garden Salad", 6.99m, "Healthy" },
                    { 7, 6, "Creamy tomato soup finished with basil and herbs.", "/images/product/49f1cf5b-e535-487a-a6df-29cad827a9c7..jpg", "Tomato Basil Soup", 5.99m, "Comfort" },
                    { 8, 7, "Crispy bread baked with garlic butter and herbs.", "/images/product/487c4c75-a4fe-4824-9bc4-956e05bce613..jpg", "Garlic Bread", 4.99m, "Classic" },
                    { 9, 8, "Classic pizza with tomato sauce, mozzarella, and basil.", "/images/product/22aa1c1c-d0d0-4bdf-814a-b56a2aeb2aee..jpg", "Margherita Pizza", 13.99m, "Vegetarian" },
                    { 10, 9, "Juicy burger with cheese, lettuce, tomato, onion, and house sauce.", "/images/product/06a7abb7-1327-41bc-b379-8834c73b9160..jpg", "Classic Cheeseburger", 12.99m, "Popular" },
                    { 11, 10, "Penne pasta tossed in a creamy Alfredo sauce.", "/images/product/cd5f7cb5-6506-45c8-9654-10a761437a82..jpg", "Penne Alfredo", 14.49m, "Creamy" },
                    { 12, 11, "Layered sandwich with vegetables, cheese, and house spread.", "/images/default.png", "Club Sandwich", 10.99m, "Quick Bite" },
                    { 13, 12, "Crispy fried fish served with fries and tartar sauce.", "/images/default.png", "Fish and Chips", 15.99m, "Crispy" },
                    { 14, 13, "Fluffy pancakes served with butter and maple syrup.", "/images/default.png", "Pancake Stack", 9.99m, "Morning" },
                    { 15, 14, "A generous platter with assorted house favorites.", "/images/default.png", "House Special Thali", 18.99m, "Special" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 14);
        }
    }
}
