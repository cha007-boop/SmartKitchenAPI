using KitchenLib.Models;
using KitchenLib.Services;
using KitchenLibTests.Fakes;

namespace KitchenLibTests.UnitTests
{
    [TestClass]
    public class GroceryServiceTests
    {
        private GroceryService _groceryService;

        [TestInitialize]
        public void TestInitialize()
        {
            _groceryService = new GroceryService(
                new FakeGroceryRepository(),
                new FakeProductInfoProvider(),
                new FakeIngredientClassifier());
        }

        [TestMethod]
        public async Task ProcessScanAsync_AddMode_IncreasesExistingQuantity()
        {
            Grocery grocery = (await _groceryService.GetByIdAsync(1, 1))!;

            await _groceryService.ProcessScanAsync(grocery.Barcode!, ScanMode.Add, 1);

            Grocery updatedGrocery = (await _groceryService.GetByIdAsync(grocery.Id, 1))!;
            Assert.AreEqual(2, updatedGrocery.Quantity);
        }

        [TestMethod]
        public async Task ProcessScanAsync_SubtractMode_DecreasesExistingQuantity()
        {
            Grocery grocery = (await _groceryService.GetByIdAsync(1, 1))!;

            await _groceryService.ProcessScanAsync(grocery.Barcode!, ScanMode.Subtract, 1);

            Grocery updatedGrocery = (await _groceryService.GetByIdAsync(grocery.Id, 1))!;
            Assert.AreEqual(0, updatedGrocery.Quantity);
        }

        [TestMethod]
        public async Task ProcessScanAsync_SubtractMode_ThrowsWhenQuantityIsZero()
        {
            Grocery grocery = (await _groceryService.GetByIdAsync(1, 1))!;
            await _groceryService.ProcessScanAsync(grocery.Barcode!, ScanMode.Subtract, 1);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                _groceryService.ProcessScanAsync(grocery.Barcode!, ScanMode.Subtract, 1));
        }

        [TestMethod]
        public async Task ProcessScanAsync_AddMode_NewKnownProduct_AddsClassifiedGrocery()
        {
            Grocery grocery = (await _groceryService.ProcessScanAsync("987654321", ScanMode.Add, 1))!;

            Assert.AreEqual(1, grocery.Quantity);
            Assert.AreEqual("987654321", grocery.Barcode);
            Assert.AreEqual("6 pieces of Chicken", grocery.Name);
            Assert.AreEqual("Chicken breast", grocery.Ingredient);
            Assert.AreEqual("Chicken,Chicken breast,poultry", grocery.Category);
            Assert.AreEqual(1, grocery.UserId);
        }

        [TestMethod]
        public async Task ProcessScanAsync_AddMode_UnknownProduct_AddsUnknownGrocery()
        {
            Grocery grocery = (await _groceryService.ProcessScanAsync("0000", ScanMode.Add, 1))!;

            Assert.AreEqual("0000", grocery.Barcode);
            Assert.AreEqual("Unknown Product", grocery.Name);
            Assert.AreEqual("Unknown", grocery.Ingredient);
            Assert.AreEqual("Unknown", grocery.Category);
            Assert.AreEqual(1, grocery.Quantity);
        }

        [TestMethod]
        public async Task GetByIdAsync_ReturnsMatchingGroceryForUser()
        {
            Grocery? result = await _groceryService.GetByIdAsync(1, 1);

            Assert.IsNotNull(result);
            Assert.AreEqual("Whole Milk 1l", result.Name);
        }

        [TestMethod]
        public async Task GetByIdAsync_ReturnsNullWhenGroceryBelongsToAnotherUser()
        {
            Grocery? result = await _groceryService.GetByIdAsync(1, 2);

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task GetAllAsync_ReturnsOnlyGroceriesForUser()
        {
            IEnumerable<Grocery> result = await _groceryService.GetAllAsync(1);

            Assert.AreEqual(1, result.Count());
            Assert.AreEqual("Whole Milk 1l", result.Single().Name);
        }

        [TestMethod]
        public async Task ManuelAddAsync_AddsGroceryWithClassifiedIngredient()
        {
            Grocery result = await _groceryService.ManuelAddAsync("Fresh basil", "Herbs", 3, 2);

            Assert.AreEqual("Fresh basil", result.Name);
            Assert.AreEqual("Basil", result.Ingredient);
            Assert.AreEqual(3, result.Quantity);
            Assert.AreEqual(2, result.UserId);
            Assert.AreEqual(2, result.Id);
        }

        [TestMethod]
        public async Task UpdateAsync_UpdatesExistingGroceryAndPreservesNullFields()
        {
            Grocery updated = new()
            {
                Name = "Fresh basil",
                Ingredient = "Herbs",
                Quantity = 4,
                Barcode = null,
                Category = null
            };

            Grocery result = (await _groceryService.UpdateAsync(1, updated, 1))!;

            Assert.AreEqual("Fresh basil", result.Name);
            Assert.AreEqual("123456789", result.Barcode);
            Assert.AreEqual(4, result.Quantity);
            Assert.AreEqual("Basil", result.Ingredient);
            Assert.IsNull(result.Category);
        }

        [TestMethod]
        public async Task UpdateAsync_ReturnsNullWhenGroceryDoesNotExist()
        {
            Grocery? result = await _groceryService.UpdateAsync(
                999,
                new Grocery { Name = "Missing", Quantity = 1 },
                1);

            Assert.IsNull(result);
        }
    }
}
