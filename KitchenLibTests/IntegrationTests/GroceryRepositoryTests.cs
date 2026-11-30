using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using KitchenLib.Repositories;
using Microsoft.Data.SqlClient;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace KitchenLibTests.IntegrationTests
{
    [DoNotParallelize]
    [TestClass]
    public sealed class GroceryRepositoryTests
    {
        private readonly List<int> userIds = new List<int> { 1, 2 };

        private IGroceryRepository _groceryRepository;
        [TestInitialize]
        public void TestInitialize()
        {
            string connectionString = "Server=tcp:smartkitchenserver.database.windows.net,1433;Initial Catalog=test-db;Persist Security Info=False;User ID=smartkitchen;Password=Password123;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

            _groceryRepository = new GroceryRepository(connectionString);

            using SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            using SqlCommand command = new SqlCommand(
                "DELETE FROM Groceries", connection);

            command.ExecuteNonQuery();
        }
        [TestMethod]
        public async Task Add_ValidGrocery_SuccessfullyAddsGroceryToDatabaseAsync()
        {
            // Arrange 
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Arla Milk 1l",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId
            };

            int countBefore = (await _groceryRepository.GetAllAsync(userId)).Count();

            // Act
            grocery.Id = (await _groceryRepository.AddAsync(grocery)).Id;

            // Assert
            Grocery groceryFromDb = (await _groceryRepository.GetAllAsync(userId)).FirstOrDefault();

            Assert.AreEqual(grocery.Barcode, groceryFromDb.Barcode);
            Assert.AreEqual(grocery.Name, groceryFromDb.Name);
            Assert.AreEqual(grocery.Quantity, groceryFromDb.Quantity);
            Assert.AreEqual(grocery.Ingredient, groceryFromDb.Ingredient);
            Assert.AreEqual(grocery.Category, groceryFromDb.Category);
            Assert.AreEqual(grocery.UserId, groceryFromDb.UserId);
        }

        [TestMethod]
        public async Task Add_ValidGroceryWithIngredientOrCategoryNull_SuccessfullyAddsGroceryToDatabaseAsync()
        {
            // Arrange 
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Arla Milk 1l",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = null,
                Category = null,
                UserId = userId
            };

            int countBefore = (await _groceryRepository.GetAllAsync(userId)).Count();

            // Act
            grocery.Id = (await _groceryRepository.AddAsync(grocery)).Id;

            // Assert
            Grocery groceryFromDb = (await _groceryRepository.GetAllAsync(userId)).FirstOrDefault();

            Assert.AreEqual(grocery.Barcode, groceryFromDb.Barcode);
            Assert.AreEqual(grocery.Name, groceryFromDb.Name);
            Assert.AreEqual(grocery.Quantity, groceryFromDb.Quantity);
            Assert.IsNull(groceryFromDb.Ingredient);
            Assert.IsNull(groceryFromDb.Category);
        }

        [TestMethod]
        public async Task Add_NameNull_ThrowsArgumentException()
        {
            // Arrange 
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = null,
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(async () => await _groceryRepository.AddAsync(grocery));


        }

        [TestMethod]
        public async Task Add_GroceryNull_ThrowsArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await _groceryRepository.AddAsync(null));
        }

        [TestMethod]
        public async Task Add_QuantityLessThan1_ThrowsException()
        {
            // Arrange 
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = -1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await _groceryRepository.AddAsync(grocery));
        }

        [TestMethod]
        public async Task GetAllAsync_ReturnsEmptyCollectionWhenNoGroceryInDatabase()
        {
            // Arrange
            int userId = userIds[0];
            int expectedCount = 0;

            // Act
            var groceries = await _groceryRepository.GetAllAsync(userId);

            // Assert
            Assert.HasCount(expectedCount, groceries);
        }

        [TestMethod]
        public async Task GetAllAsync_ReturnsAddedGroceries()
        {
            // Arrange
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId
            };
            int countBefore = (await _groceryRepository.GetAllAsync(userId)).ToList().Count;

            await _groceryRepository.AddAsync(grocery);

            // Act
            var groceries = await _groceryRepository.GetAllAsync(userId);

            // Assert
            Assert.HasCount(countBefore + 1, groceries);
        }
        [TestMethod]
        public async Task GetByIdAsync_ExistingId_GetsSuccessfully()
        {
            // Arrange
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId
            };

            grocery.Id = (await _groceryRepository.AddAsync(grocery)).Id;

            // Act
            Grocery? foundGrocery = await _groceryRepository.GetByIdAsync(grocery.Id, userId);

            // Assert
            Assert.IsNotNull(foundGrocery);
            Assert.AreEqual(grocery.Barcode, foundGrocery.Barcode);
            Assert.AreEqual(grocery.Name, foundGrocery.Name);
            Assert.AreEqual(grocery.Quantity, foundGrocery.Quantity);
            Assert.AreEqual(grocery.Ingredient, foundGrocery.Ingredient);
            Assert.AreEqual(grocery.Category, foundGrocery.Category);

        }

        [TestMethod]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            // Act
            int userId = userIds[0];
            Grocery? foundGrocery = await _groceryRepository.GetByIdAsync(0, userId);

            // Assert
            Assert.IsNull(foundGrocery);
        }
        [TestMethod]
        public async Task GetByBarcode_ExistingBarcode_GetsSuccessfully()
        {
            // Arrange
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId
            };

            _groceryRepository.AddAsync(grocery);

            // Act
            Grocery? foundGrocery = await _groceryRepository.GetByBarcodeAsync(grocery.Barcode, userId);

            // Assert
            Assert.IsNotNull(foundGrocery);
            Assert.AreEqual(grocery.Barcode, foundGrocery.Barcode);
            Assert.AreEqual(grocery.Name, foundGrocery.Name);
            Assert.AreEqual(grocery.Quantity, foundGrocery.Quantity);
            Assert.AreEqual(grocery.Ingredient, foundGrocery.Ingredient);
            Assert.AreEqual(grocery.Category, foundGrocery.Category);

        }
        [TestMethod]
        public async Task GetByBarcodeAsync_NonExistentBarcode_ReturnsNull()
        {
            // Act
            int userId = userIds[0];
            Grocery? foundGrocery = await _groceryRepository.GetByBarcodeAsync("0", userId);

            // Assert
            Assert.IsNull(foundGrocery);
        }

        [TestMethod]
        public async Task UpdateAsync_SuccessfullyUpdatesGroceryInDatabase()
        {
            // Arrange
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId
            };
            await _groceryRepository.AddAsync(grocery);

            Grocery updatedGrocery = new Grocery
            {
                Id = grocery.Id,
                Name = "Updated Milk",
                Barcode = "123444211",
                Quantity = 2,
                Ingredient = "Updated Milk",
                Category = "Updated Dairy",
                UserId = userId
            };
            // Act
            await _groceryRepository.UpdateAsync(grocery.Id, updatedGrocery, userId);

            // Assert
            Grocery? groceryFromDb = await _groceryRepository.GetByIdAsync(grocery.Id, userId);

            Assert.IsNotNull(groceryFromDb);
            Assert.AreEqual(updatedGrocery.Barcode, groceryFromDb.Barcode);
            Assert.AreEqual(updatedGrocery.Name, groceryFromDb.Name);
            Assert.AreEqual(updatedGrocery.Quantity, groceryFromDb.Quantity);
            Assert.AreEqual(updatedGrocery.Ingredient, groceryFromDb.Ingredient);
            Assert.AreEqual(updatedGrocery.Category, groceryFromDb.Category);
        }
        [TestMethod]
        public async Task DeleteAsync_SuccessfullyDeletesGroceryFromDatabase()
        {
            // Arrange
            int userId = userIds[0];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId
            };
            grocery.Id = (await _groceryRepository.AddAsync(grocery)).Id;

            // Act
            await _groceryRepository.DeleteAsync(grocery.Id, userId);

            // Assert
            Grocery? deletedGrocery = await _groceryRepository.GetByIdAsync(grocery.Id, userId);
            Assert.IsNull(deletedGrocery);
        }

        [TestMethod]
        public async Task DeleteAsync_NonExistentId_ReturnsNull()
        {
            // Arrange 
            int userId = userIds[0];
            int idToDelete = 0;

            // Act
            Grocery? deletedGrocery = await _groceryRepository.DeleteAsync(idToDelete, userId);

            // Assert
            Assert.IsNull(deletedGrocery);
        }

        [TestMethod]
        public async Task GetAllAsync_user2_CannotReadUser1Groceries()
        {
            // Arrange
            int userId1 = userIds[0];
            int userId2 = userIds[1];
            Grocery grocery = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId1
            };

            int expectedCount = 0;

            await _groceryRepository.AddAsync(grocery);

            // Act
            var user2Groceries = await _groceryRepository.GetAllAsync(userId2);

            Assert.HasCount(expectedCount, user2Groceries.Where(g => g.UserId == userId1));
        }

        [TestMethod]
        public async Task DeleteAsync_user1TryingToDeleteUser2Grocery_ReturnsNull()
        {
            // Arrange
            int userId1 = userIds[0];
            int userId2 = userIds[1];
            Grocery grocery1 = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId1
            };
            Grocery grocery2 = new Grocery
            {
                Id = 1,
                Name = "NotMilk",
                Barcode = "6343112",
                Quantity = 1,
                Ingredient = "Definitely not Milk",
                Category = "Also not Dairy",
                UserId = userId2
            };

            grocery1.Id = (await _groceryRepository.AddAsync(grocery1)).Id;
            grocery2.Id = (await _groceryRepository.AddAsync(grocery2)).Id;

            // Act
            var deletedGrocery = await _groceryRepository.DeleteAsync(grocery2.Id, userId1);

            // Assert
            Assert.IsNull(deletedGrocery);
        }

        [TestMethod]
        public async Task UpdateAsync_user1TryingToUpdateUser2Grocery_ReturnsNull()
        {
            // Arrange
            int userId1 = userIds[0];
            int userId2 = userIds[1];
            Grocery grocery1 = new Grocery
            {
                Id = 1,
                Name = "Milk",
                Barcode = "123444211",
                Quantity = 1,
                Ingredient = "Milk",
                Category = "Dairy",
                UserId = userId1
            };
            Grocery grocery2 = new Grocery
            {
                Id = 1,
                Name = "NotMilk",
                Barcode = "6343112",
                Quantity = 1,
                Ingredient = "Definitely not Milk",
                Category = "Also not Dairy",
                UserId = userId2
            };

            grocery1.Id = (await _groceryRepository.AddAsync(grocery1)).Id;
            grocery2.Id = (await _groceryRepository.AddAsync(grocery2)).Id;

            // Act
            var updatedGrocery = await _groceryRepository.UpdateAsync(grocery2.Id, grocery1, userId1);

            // Assert
            Assert.IsNull(updatedGrocery);
        }
    }
}
