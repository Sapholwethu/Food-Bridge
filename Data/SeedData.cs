using FoodBridge.Models;

namespace FoodBridge.Data
{
    public static class SeedData
    {
        public static void Initialize(FoodBridgeDbContext context)
        {
            if (context.Categories.Any())
            {
                return;
            }
            //Categories
            var bakery = new Category { Name = "Bakery" };
            var produce = new Category { Name = "Produce" };
            var cookedMeals = new Category { Name = "Cooked Meals" };
            var dairy = new Category { Name = "Dairy" };
            var pantry = new Category { Name = "Pantry" };
            context.Categories.AddRange(bakery, produce, cookedMeals, dairy, pantry);
            context.SaveChanges();

            //ItemTypes
            var itemTypes = new List<ItemType>
            {
                //Bakery
                new ItemType { Name = "Bread", CategoryId = bakery.CategoryId },
                new ItemType { Name = "Pastries", CategoryId = bakery.CategoryId },
                new ItemType { Name = "Cakes", CategoryId = bakery.CategoryId },

                //Produce
                new ItemType { Name = "Fruit", CategoryId = produce.CategoryId },
                new ItemType { Name = "Vegetables", CategoryId = produce.CategoryId },
                new ItemType { Name = "Herbs", CategoryId = produce.CategoryId },

                //Cooked Meals
                new ItemType { Name = "Curry", CategoryId = cookedMeals.CategoryId },
                new ItemType { Name = "Stew", CategoryId = cookedMeals.CategoryId },
                new ItemType { Name = "Rice & Pap", CategoryId = cookedMeals.CategoryId },
                new ItemType { Name = "Sandwiches", CategoryId = cookedMeals.CategoryId },

                //Dairy
                new ItemType { Name = "Milk", CategoryId = dairy.CategoryId },
                new ItemType { Name = "Yoghurt", CategoryId = dairy.CategoryId },
                new ItemType { Name = "Cheese", CategoryId = dairy.CategoryId },

                //Pantry
                new ItemType { Name = "Tinned Goods", CategoryId = pantry.CategoryId },
                new ItemType { Name = "Grains & Cereal", CategoryId = pantry.CategoryId },
                new ItemType { Name = "Beverages", CategoryId = pantry.CategoryId }
            };
            context.ItemTypes.AddRange(itemTypes);
            context.SaveChanges();

            //Suburbs
            var suburbs = new List<Suburb>
            {
                new Suburb { Name = "Hatfield" },
                new Suburb { Name = "Sunnyside" },
                new Suburb { Name = "Arcadia" },
                new Suburb { Name = "Brooklyn" },
                new Suburb { Name = "Menlyn" }
            };
            context.Suburbs.AddRange(suburbs);
            context.SaveChanges();

            //Storage
            var storages = new List<Storage>
            {
                new Storage { Name = "Ambient" },
                new Storage { Name = "Chilled" },
                new Storage { Name = "Frozen" }
            };
            context.Storages.AddRange(storages);
            context.SaveChanges();

            //Users
            var users = new List<User>
            {
                new User { FirstName = "Deborah", LastName = "Wayne", PhoneNumber = "082 569 6397" },
                new User { FirstName = "Rashida", LastName = "Duvall", PhoneNumber = "072 699 8093" },
                new User { FirstName = "Kojo", LastName = "Achebe", PhoneNumber = "064 562 4984" },
                new User { FirstName = "Shaquille", LastName = "Johnson", PhoneNumber = "082 224 8579" }
            };
            context.Users.AddRange(users);
            context.SaveChanges();

            //FoodItems (with ImagePath)
            var foodItems = new List<FoodItem>
            {
                new FoodItem
                {
                    ItemName = "Banana Bread",
                    CategoryId = bakery.CategoryId,
                    ItemTypeId = itemTypes.First(t => t.Name == "Bread").ItemTypeId,
                    SuburbId = suburbs.First(s => s.Name == "Hatfield").SuburbId,
                    StorageId = storages.First(s => s.Name == "Ambient").StorageId,
                    Quantity = 6,
                    BestBefore = new DateTime(2026, 10, 15),
                    ItemNotes = "Freshly baked banana bread. Contains gluten. Store in a cool, dry place.",
                    Status = "Available",
                    PostedByUserId = users[0].UserId,
                    ImagePath = "/Images/BananaBread.jpg"
                },
                new FoodItem
                {
                    ItemName = "Chicken Sandwich",
                    CategoryId = cookedMeals.CategoryId,
                    ItemTypeId = itemTypes.First(t => t.Name == "Sandwiches").ItemTypeId,
                    SuburbId = suburbs.First(s => s.Name == "Sunnyside").SuburbId,
                    StorageId = storages.First(s => s.Name == "Chilled").StorageId,
                    Quantity = 4,
                    BestBefore = new DateTime(2026, 10, 12),
                    ItemNotes = "Crispy chicken fillets served with fresh lettuce in a sandwich. Keep refrigerated.",
                    Status = "Available",
                    PostedByUserId = users[1].UserId,
                    ImagePath = "/Images/Chicken.jpg"
                },
                new FoodItem
                {
                    ItemName = "Sweet Potatoes",
                    CategoryId = produce.CategoryId,
                    ItemTypeId = itemTypes.First(t => t.Name == "Vegetables").ItemTypeId,
                    SuburbId = suburbs.First(s => s.Name == "Brooklyn").SuburbId,
                    StorageId = storages.First(s => s.Name == "Ambient").StorageId,
                    Quantity = 10,
                    BestBefore = new DateTime(2026, 10, 20),
                    ItemNotes = "Fresh, uncut sweet potatoes. Store in a cool, dark and dry place.",
                    Status = "Claimed",
                    PostedByUserId = users[2].UserId,
                    ImagePath = "/Images/SweetPotatoes.jpg"
                },
                new FoodItem
                {
                    ItemName = "Cheese",
                    CategoryId = dairy.CategoryId,
                    ItemTypeId = itemTypes.First(t => t.Name == "Cheese").ItemTypeId,
                    SuburbId = suburbs.First(s => s.Name == "Menlyn").SuburbId,
                    StorageId = storages.First(s => s.Name == "Chilled").StorageId,
                    Quantity = 3,
                    BestBefore = new DateTime(2026, 10, 18),
                    ItemNotes = "Fresh cheese portions. Keep refrigerated and sealed to maintain freshness.",
                    Status = "Available",
                    PostedByUserId = users[3].UserId,
                    ImagePath = "/Images/cheese.jpg"
                },
                new FoodItem
                {
                    ItemName = "Granola",
                    CategoryId = pantry.CategoryId,
                    ItemTypeId = itemTypes.First(t => t.Name == "Grains & Cereal").ItemTypeId,
                    SuburbId = suburbs.First(s => s.Name == "Arcadia").SuburbId,
                    StorageId = storages.First(s => s.Name == "Ambient").StorageId,
                    Quantity = 12,
                    BestBefore = new DateTime(2026, 11, 11),
                    ItemNotes = "Homemade granola containing oats, nuts and dried fruit. Store in an airtight container in a cool, dry place.",
                    Status = "Available",
                    PostedByUserId = users[0].UserId,
                    ImagePath = "/Images/Granola.jpg"
                },
                new FoodItem
                {
                    ItemName = "Watermelons",
                    CategoryId = produce.CategoryId,
                    ItemTypeId = itemTypes.First(t => t.Name == "Fruit").ItemTypeId,
                    SuburbId = suburbs.First(s => s.Name == "Hatfield").SuburbId,
                    StorageId = storages.First(s => s.Name == "Ambient").StorageId,
                    Quantity = 5,
                    BestBefore = new DateTime(2026, 10, 20),
                    ItemNotes = "Fresh, whole watermelons. Store in a cool place and refrigerate after cutting.",
                    Status = "Claimed",
                    PostedByUserId = users[1].UserId,
                    ImagePath = "/Images/Watermelons.jpg"
                }
            };
            context.FoodItems.AddRange(foodItems);
            context.SaveChanges();

            //Claimed Items
            var claimedItem1 = foodItems.First(f => f.ItemName == "Sweet Potatoes");
            var claimedItem2 = foodItems.First(f => f.ItemName == "Watermelons");
            context.Claims.AddRange(
                new Claim
                {
                    FoodItemId = claimedItem1.FoodItemId,
                    ClaimedByUserId = users[3].UserId,
                    ClaimDate = DateTime.Now.AddDays(-1)
                },
                new Claim
                {
                    FoodItemId = claimedItem2.FoodItemId,
                    ClaimedByUserId = users[2].UserId,
                    ClaimDate = DateTime.Now.AddDays(-2)
                }
            );
            context.SaveChanges();

            //Donations
            context.Donations.Add(new Donation
            {
                UserId = users[0].UserId,
                Amount = 5250.00m,
                DonationDate = DateTime.Now.AddDays(-3)
            });
            context.SaveChanges();
        }
    }
}