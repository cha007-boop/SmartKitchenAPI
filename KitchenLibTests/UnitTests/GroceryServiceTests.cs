using KitchenLib.Interfaces.Services;
using KitchenLib.Models;
using KitchenLib.Services;
using KitchenLibTests.Fakes;
using Moq;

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
        public async Task ProcessScanAsync_SubtractMode_ThrowsWhenGroceryDoesNotExist()
        {
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _groceryService.ProcessScanAsync("missing", ScanMode.Subtract, 1));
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
        public async Task ProcessScanAsync_AddMode_ClassifierArgumentException_AddsUnknownIngredient()
        {
            Mock<IProductInfoProvider> productProvider = new();
            productProvider
                .Setup(provider => provider.GetByBarcodeAsync("1111"))
                .ReturnsAsync(new ProductInfo
                {
                    Barcode = "1111",
                    Name = "Unclassified product",
                    Categories = ""
                });

            Mock<IIngredientClassifier> classifier = new();
            classifier
                .Setup(item => item.ClassifyAsync(It.IsAny<ProductInfo>()))
                .ThrowsAsync(new ArgumentException("No matching ingredient."));

            GroceryService service = new(
                new FakeGroceryRepository(),
                productProvider.Object,
                classifier.Object);

            Grocery result = (await service.ProcessScanAsync("1111", ScanMode.Add, 1))!;

            Assert.AreEqual("Unclassified product", result.Name);
            Assert.AreEqual("Unknown", result.Ingredient);
            Assert.AreEqual("", result.Category);
        }

        [TestMethod]
        public async Task ProcessScanAsync_UnknownMode_ReturnsExistingGroceryUnchanged()
        {
            Grocery before = (await _groceryService.GetByIdAsync(1, 1))!;

            Grocery result = (await _groceryService.ProcessScanAsync(
                before.Barcode!, (ScanMode)999, 1))!;

            Assert.AreEqual(before.Quantity, result.Quantity);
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
        public async Task ManuelAddAsync_ClassifierArgumentException_UsesEnteredIngredient()
        {
            Mock<IIngredientClassifier> classifier = new();
            classifier
                .Setup(item => item.ClassifyAsync(It.IsAny<ProductInfo>()))
                .ThrowsAsync(new ArgumentException("No matching ingredient."));

            GroceryService service = new(
                new FakeGroceryRepository(),
                new FakeProductInfoProvider(),
                classifier.Object);

            Grocery result = await service.ManuelAddAsync("Special spice", "Spices", 2, 1);

            Assert.AreEqual("Spices", result.Ingredient);
            Assert.AreEqual(2, result.Quantity);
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

        [TestMethod]
        public async Task UpdateAsync_DeletesGroceryWhenBarcodeIsEmptyAndQuantityIsZero()
        {
            Grocery? result = await _groceryService.UpdateAsync(
                1,
                new Grocery { Name = "Consumed milk", Barcode = " ", Quantity = 0 },
                1);

            Assert.IsNotNull(result);
            Assert.IsNull(await _groceryService.GetByIdAsync(1, 1));
        }

        [TestMethod]
        public async Task UpdateAsync_ClassifierArgumentException_UsesEnteredIngredient()
        {
            Mock<IIngredientClassifier> classifier = new();
            classifier
                .Setup(item => item.ClassifyAsync(It.IsAny<ProductInfo>()))
                .ThrowsAsync(new ArgumentException("No matching ingredient."));

            GroceryService service = new(
                new FakeGroceryRepository(),
                new FakeProductInfoProvider(),
                classifier.Object);

            Grocery result = (await service.UpdateAsync(
                1,
                new Grocery
                {
                    Name = "Special spice",
                    Ingredient = "Spices",
                    Quantity = 2,
                    Barcode = "9999"
                },
                1))!;

            Assert.AreEqual("Spices", result.Ingredient);
            Assert.AreEqual("9999", result.Barcode);
        }
    }
}
