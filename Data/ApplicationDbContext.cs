using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace YumBlazor.Data
{
	public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
	{
		public DbSet<Category> Category { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ShoppingCart> ShoppingCart { get; set; }
        public DbSet<OrderHeader> OrderHeader { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			builder.Entity<Product>()
				.Property(product => product.Price)
				.HasColumnType("decimal(18,2)");

			builder.Entity<Category>().HasData(
				new Category { Id = 1, Name = "Appetizer" },
				new Category { Id = 2, Name = "Entree" },
				new Category { Id = 3, Name = "Dessert" },
				new Category { Id = 4, Name = "Beverage" },
				new Category { Id = 5, Name = "Salad" },
				new Category { Id = 6, Name = "Soup" },
				new Category { Id = 7, Name = "Side Dish" },
				new Category { Id = 8, Name = "Pizza" },
				new Category { Id = 9, Name = "Burger" },
				new Category { Id = 10, Name = "Pasta" },
				new Category { Id = 11, Name = "Sandwich" },
				new Category { Id = 12, Name = "Seafood" },
				new Category { Id = 13, Name = "Breakfast" },
				new Category { Id = 14, Name = "Special" }
			);

			builder.Entity<Product>().HasData(
				new Product
				{
					Id = 1,
					Name = "Jelebi",
					Price = 20.00m,
					Description = "Crispy, syrup-soaked Indian sweet served fresh.",
					SpecialTag = "Sweet",
					CategoryId = 1,
					ImageUrl = "/images/default.png"
				},
				new Product
				{
					Id = 2,
					Name = "Bruschetta",
					Price = 7.99m,
					Description = "Toasted bread topped with tomatoes, basil, garlic, and olive oil.",
					SpecialTag = "Chef's Pick",
					CategoryId = 1,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 3,
					Name = "Grilled Chicken Plate",
					Price = 16.99m,
					Description = "Tender grilled chicken served with seasoned vegetables and rice.",
					SpecialTag = "Popular",
					CategoryId = 2,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 4,
					Name = "Chocolate Lava Cake",
					Price = 8.49m,
					Description = "Warm chocolate cake with a molten center and vanilla cream.",
					SpecialTag = "Sweet",
					CategoryId = 3,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 5,
					Name = "Fresh Lime Soda",
					Price = 3.99m,
					Description = "Refreshing lime soda served chilled.",
					SpecialTag = "Fresh",
					CategoryId = 4,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 6,
					Name = "Garden Salad",
					Price = 6.99m,
					Description = "Crisp lettuce, cucumber, tomato, onion, and house dressing.",
					SpecialTag = "Healthy",
					CategoryId = 5,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 7,
					Name = "Tomato Basil Soup",
					Price = 5.99m,
					Description = "Creamy tomato soup finished with basil and herbs.",
					SpecialTag = "Comfort",
					CategoryId = 6,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 8,
					Name = "Garlic Bread",
					Price = 4.99m,
					Description = "Crispy bread baked with garlic butter and herbs.",
					SpecialTag = "Classic",
					CategoryId = 7,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 9,
					Name = "Margherita Pizza",
					Price = 13.99m,
					Description = "Classic pizza with tomato sauce, mozzarella, and basil.",
					SpecialTag = "Vegetarian",
					CategoryId = 8,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 10,
					Name = "Classic Cheeseburger",
					Price = 12.99m,
					Description = "Juicy burger with cheese, lettuce, tomato, onion, and house sauce.",
					SpecialTag = "Popular",
					CategoryId = 9,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 11,
					Name = "Penne Alfredo",
					Price = 14.49m,
					Description = "Penne pasta tossed in a creamy Alfredo sauce.",
					SpecialTag = "Creamy",
					CategoryId = 10,
					ImageUrl = "/images/default.png"
                },
				new Product
				{
					Id = 12,
					Name = "Club Sandwich",
					Price = 10.99m,
					Description = "Layered sandwich with vegetables, cheese, and house spread.",
					SpecialTag = "Quick Bite",
					CategoryId = 11,
					ImageUrl = "/images/default.png"
				},
				new Product
				{
					Id = 13,
					Name = "Fish and Chips",
					Price = 15.99m,
					Description = "Crispy fried fish served with fries and tartar sauce.",
					SpecialTag = "Crispy",
					CategoryId = 12,
					ImageUrl = "/images/default.png"
				},
				new Product
				{
					Id = 14,
					Name = "Pancake Stack",
					Price = 9.99m,
					Description = "Fluffy pancakes served with butter and maple syrup.",
					SpecialTag = "Morning",
					CategoryId = 13,
					ImageUrl = "/images/default.png"
				},
				new Product
				{
					Id = 15,
					Name = "House Special Thali",
					Price = 18.99m,
					Description = "A generous platter with assorted house favorites.",
					SpecialTag = "Special",
					CategoryId = 14,
					ImageUrl = "/images/default.png"
				}
			);
		}
	}
}
